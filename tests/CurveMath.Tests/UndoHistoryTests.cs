using System.Collections.Generic;
using System.Linq;
using RealisticRoads;
using Xunit;

// The undo history keeps whole operations: a median cut's parts (one group)
// are kept or dropped together, never in part.
public class UndoHistoryTests
{
    private static List<int> TwoPartsThenSingles(int singles)
    {
        var groups = new List<int> { 7, 7 };              // operation A: two parts
        for (int i = 0; i < singles; i++) groups.Add(0);  // single builds
        return groups;
    }

    private static List<int> Apply(List<int> groups, List<int> drop)
    {
        var kept = new List<int>();
        for (int i = 0; i < groups.Count; i++) if (!drop.Contains(i)) kept.Add(groups[i]);
        return kept;
    }

    [Fact]
    public void Counts_a_group_as_one_operation()
    {
        Assert.Equal(20, UndoHistory.Operations(TwoPartsThenSingles(19)));
    }

    [Fact]
    public void Twenty_operations_with_a_two_part_one_are_all_kept()
    {
        // 21 records, 20 operations: a 20-operation history keeps A whole
        // (a 20-record one would have dropped A's first part).
        Assert.Empty(UndoHistory.Evict(TwoPartsThenSingles(19), 20));
    }

    [Fact]
    public void The_oldest_operation_goes_whole()
    {
        var groups = TwoPartsThenSingles(20);             // 21 operations
        var drop = UndoHistory.Evict(groups, 20);
        Assert.Equal(new List<int> { 0, 1 }, drop);       // both of A's parts
        var kept = Apply(groups, drop);
        Assert.DoesNotContain(7, kept);
        Assert.Equal(20, UndoHistory.Operations(kept));
    }

    [Fact]
    public void Undoing_the_newer_builds_reaches_A_whole()
    {
        var groups = TwoPartsThenSingles(19);
        for (int i = 0; i < 19; i++)
        {
            var undo = UndoHistory.Newest(groups);
            Assert.Single(undo);
            groups = Apply(groups, undo);
        }
        Assert.Equal(new List<int> { 1, 0 }, UndoHistory.Newest(groups));   // both parts, newest first
    }

    [Fact]
    public void A_group_split_by_other_builds_is_still_one_operation()
    {
        var groups = new List<int> { 0, 5, 0, 5, 0 };
        Assert.Equal(4, UndoHistory.Operations(groups));
        var drop = UndoHistory.Evict(new List<int> { 5, 0, 5, 0 }, 2);
        Assert.Equal(new List<int> { 0, 2 }, drop);
    }
}
