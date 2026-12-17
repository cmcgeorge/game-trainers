using System.Buffers.Binary;
using System.Text;

namespace YuGiOhEarlyDaysCollectionTrainer.Game;

/// <summary>One entry of a card store as read from guest memory.</summary>
public readonly record struct CardCount(int Index, int Copies, int InDeck, int InSideDeck, bool Known = true);

/// <summary>Outcome of an edit. <see cref="Message"/> is always fit to show the user.</summary>
public readonly record struct EditResult(bool Ok, int Changed, string Message)
{
    public static EditResult Fail(string message) => new(false, 0, message);
}

/// <summary>
/// The negated 16-bit word sum the Game Boy Advance titles guard their save blocks with — the formula the
/// collection's own handlers recompute after every "unlock all cards" pass.
/// </summary>
public static class Checksums
{
    /// <summary>Negated sum of the block's little-endian words, or null when the block cannot be read whole.</summary>
    public static ushort? Compute(IGuestBus bus, ChecksumBlock block)
    {
        var data = bus.ReadBytes(block.Start, block.WordCount * 2);
        return data is null ? null : Compute(data);
    }

    public static ushort Compute(ReadOnlySpan<byte> words)
    {
        uint sum = 0;
        for (int i = 0; i + 1 < words.Length; i += 2)
            sum += BinaryPrimitives.ReadUInt16LittleEndian(words[i..]);
        return (ushort)(0 - sum);
    }

    /// <summary>True when the stored word matches the block as it stands; null when memory is unreadable.</summary>
    public static bool? Verify(IGuestBus bus, ChecksumBlock block)
    {
        var computed = Compute(bus, block);
        if (computed is null || !bus.TryReadValue(block.Store, 2, out uint stored)) return null;
        return stored == computed.Value;
    }

    /// <summary>
    /// Rewrites every checksum in declaration order — order matters where blocks nest (7 Trials to Glory's
    /// save block contains its card block's checksum).
    /// </summary>
    public static bool Fix(IGuestBus bus, IReadOnlyList<ChecksumBlock> blocks)
    {
        foreach (var block in blocks)
        {
            var computed = Compute(bus, block);
            if (computed is null) return false;
            if (bus.TryReadValue(block.Store, 2, out uint stored) && stored == computed.Value) continue;
            if (!bus.WriteValue(block.Store, 2, computed.Value)) return false;
        }
        return true;
    }

    /// <summary>True when <paramref name="address"/> falls inside a block's summed range.</summary>
    public static bool Covers(IReadOnlyList<ChecksumBlock> blocks, GuestAddress address, int width)
    {
        foreach (var b in blocks)
        {
            long start = b.Start.Address, end = start + b.WordCount * 2L;
            if (address.Address < end && address.Address + width > start) return true;
        }
        return false;
    }
}

/// <summary>
/// Reads and edits a game's card (or dice) collection. Every edit is read-validate-write: the store is read
/// back first, the edit refuses to run against memory that does not look like an initialised collection, and
/// only the entries that actually change are written.
/// </summary>
public static class CardStore
{
    /// <summary>Above this many copies a byte is taken to be uninitialised memory rather than a count.</summary>
    public const int PlausibleByteCopies = 99;

    /// <summary>Reads every entry, or null when guest memory is unavailable.</summary>
    public static CardCount[]? Read(IGuestBus bus, CardStoreLayout layout)
    {
        var raw = bus.ReadBytes(layout.Base, layout.SpanLength);
        return raw is null ? null : Decode(layout, raw);
    }

    public static CardCount[] Decode(CardStoreLayout layout, ReadOnlySpan<byte> raw)
    {
        var result = new CardCount[layout.Count];
        for (int i = 0; i < layout.Count; i++)
        {
            int offset = i * layout.Stride;
            if (layout.Kind == CardStoreKind.ByteArray)
            {
                bool known = raw[offset] != layout.EmptyMarker;
                result[i] = new CardCount(i, known ? raw[offset] : 0, 0, 0, known);
                continue;
            }

            ushort word = BinaryPrimitives.ReadUInt16LittleEndian(raw[offset..]);
            int copies = (word >> layout.CopiesShift) & layout.CopiesFieldMax;
            int deck = layout.DeckShift < 0 ? 0 : (word >> layout.DeckShift) & ((1 << layout.DeckBits) - 1);
            int side = layout.SideShift < 0 ? 0 : (word >> layout.SideShift) & ((1 << layout.SideBits) - 1);
            result[i] = new CardCount(i, copies, deck, side);
        }
        return result;
    }

    /// <summary>
    /// Decides whether guest memory currently holds a real collection. Before a game has created or loaded
    /// its save the region is boot-time garbage or 0xFF fill, and writing counts into that is how a save
    /// gets corrupted — so every edit runs this first.
    /// </summary>
    public static bool LooksInitialised(IGuestBus bus, GameProfile profile, out string reason)
    {
        reason = "";
        var layout = profile.Cards;
        if (layout is null)
        {
            reason = "This game has no card collection.";
            return false;
        }

        foreach (var block in profile.Checksums)
        {
            bool? ok = Checksums.Verify(bus, block);
            if (ok is null)
            {
                reason = "The save block could not be read.";
                return false;
            }
            if (!ok.Value)
            {
                reason = $"The {block.Name.ToLowerInvariant()} checksum does not verify — start or load a game first, and let it reach its main menu.";
                return false;
            }
        }

        var counts = Read(bus, layout);
        if (counts is null)
        {
            reason = "The card collection could not be read.";
            return false;
        }

        if (profile.Checksums.Length > 0) return true;   // a verified checksum is a stronger test than any heuristic

        int limit = Math.Min(layout.CopiesFieldMax, PlausibleByteCopies);
        int wild = counts.Count(c => c.Copies > limit);
        if (wild > layout.Count / 50)
        {
            reason = $"{wild} of {layout.Count} entries hold more than {limit} copies, which is what uninitialised memory looks like — start or load a game first.";
            return false;
        }

        // Where the deck's location is known it must hold real card numbers: random memory almost never does.
        if (layout.Deck is { } deck)
        {
            var raw = bus.ReadBytes(deck.Address, deck.Count * 2);
            if (raw is null)
            {
                reason = "The deck list could not be read.";
                return false;
            }
            int last = layout.FirstNumber + layout.Count - 1;
            for (int i = 0; i < deck.Count; i++)
            {
                int card = BinaryPrimitives.ReadUInt16LittleEndian(raw.AsSpan(i * 2));
                if (card > last)
                {
                    reason = $"Deck slot {i + 1} holds {card}, which is not a card number (1–{last}) — start or load a game first.";
                    return false;
                }
            }
        }
        return true;
    }

    /// <summary>Sets the trunk count of each listed entry. Entries already at the requested value are skipped.</summary>
    public static EditResult SetCopies(IGuestBus bus, GameProfile profile, IEnumerable<(int Index, int Copies)> edits)
    {
        var layout = profile.Cards;
        if (layout is null) return EditResult.Fail("This game has no card collection.");
        if (!LooksInitialised(bus, profile, out string reason)) return EditResult.Fail(reason);

        var raw = bus.ReadBytes(layout.Base, layout.SpanLength);
        if (raw is null) return EditResult.Fail("The card collection could not be read.");

        int max = Math.Min(layout.MaxCopies, layout.CopiesFieldMax);
        int changed = 0;
        long delta = 0;

        foreach (var (index, wanted) in edits)
        {
            if (index < 0 || index >= layout.Count) continue;
            int copies = Math.Clamp(wanted, 0, max);
            int offset = index * layout.Stride;

            if (layout.Kind == CardStoreKind.ByteArray)
            {
                // "Never owned" already reads as zero copies: asking for zero must not turn it into "owned, none spare".
                bool empty = raw[offset] == layout.EmptyMarker;
                if (empty ? copies == 0 : raw[offset] == copies) continue;
                delta += copies - (empty ? 0 : raw[offset]);
                raw[offset] = (byte)copies;
                if (!bus.Write(layout.AddressOf(index), [(byte)copies]))
                    return new EditResult(false, changed, $"Write failed at {layout.AddressOf(index)}.");
            }
            else
            {
                ushort word = BinaryPrimitives.ReadUInt16LittleEndian(raw.AsSpan(offset));
                int old = (word >> layout.CopiesShift) & layout.CopiesFieldMax;
                if (old == copies) continue;
                delta += copies - old;
                ushort updated = (ushort)((word & ~layout.CopiesMask) | ((uint)copies << layout.CopiesShift));
                BinaryPrimitives.WriteUInt16LittleEndian(raw.AsSpan(offset), updated);
                if (!bus.WriteValue(layout.AddressOf(index), 2, updated))
                    return new EditResult(false, changed, $"Write failed at {layout.AddressOf(index)}.");
            }
            changed++;
        }

        if (changed == 0) return new EditResult(true, 0, "Nothing to change.");

        // The games that keep a running total keep it in step with the trunk; move it by the same amount
        // rather than recomputing it, so whatever base the game counts from is preserved.
        if (layout.TotalWord is { } totalAddress && delta != 0)
        {
            if (!bus.TryReadValue(totalAddress, 2, out uint total))
                return new EditResult(false, changed, "The collection total could not be read back.");
            uint updated = (uint)Math.Clamp(total + delta, 0, ushort.MaxValue);
            if (!bus.WriteValue(totalAddress, 2, updated))
                return new EditResult(false, changed, "The collection total could not be written.");
        }

        if (!Checksums.Fix(bus, profile.Checksums))
            return new EditResult(false, changed, "Counts were written but the save checksum could not be rewritten — do not save in-game; reload instead.");

        return new EditResult(true, changed, $"Updated {changed} {Plural(layout.Noun, changed)}.");
    }

    /// <summary>"card"/"cards", "die"/"dice".</summary>
    public static string Plural(string noun, int count) =>
        count == 1 ? noun : noun == "die" ? "dice" : noun + "s";

    public static EditResult SetAll(IGuestBus bus, GameProfile profile, int copies)
    {
        if (profile.Cards is null) return EditResult.Fail("This game has no card collection.");
        return SetCopies(bus, profile, Enumerable.Range(0, profile.Cards.Count).Select(i => (i, copies)));
    }
}

/// <summary>Reads a ROM's fixed-width card-name table through the guest bus.</summary>
public static class CardNames
{
    /// <summary>Names in store order, or null when the table is unreadable or does not look like text.</summary>
    public static string[]? Load(IGuestBus bus, NameTable table)
    {
        if (bus.Platform != Platform.GameBoyAdvance) return null;
        var raw = bus.ReadBytes(new GuestAddress(MgbaLayout.RomBase + (uint)table.RomOffset), table.Stride * table.Count);
        return raw is null ? null : Decode(raw, table);
    }

    public static string[]? Decode(ReadOnlySpan<byte> raw, NameTable table)
    {
        if (raw.Length < table.Stride * table.Count) return null;
        var names = new string[table.Count];
        int named = 0;
        for (int i = 0; i < table.Count; i++)
        {
            var entry = raw.Slice(i * table.Stride, table.Stride);
            int length = entry.IndexOf((byte)0);
            if (length < 0) return null;                       // every entry is NUL-terminated
            foreach (byte b in entry[..length])
                if (b < 0x20 || b > 0x7E) return null;         // ...and plain ASCII
            names[i] = Encoding.ASCII.GetString(entry[..length]);
            if (length > 0) named++;
        }
        return named >= table.Count * 9 / 10 ? names : null;   // a table of blanks is not a name table
    }
}
