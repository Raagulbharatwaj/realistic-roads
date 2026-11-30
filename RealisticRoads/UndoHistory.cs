using System.Collections.Generic;

namespace RealisticRoads
{
    // The undo history's rules, on its records' groups alone (oldest first; 0:
    // a build of its own, else every record of that group is one operation, a
    // median cut's parts or a curve and its parallel line). No game code: run
    // by the tests outside the game.
    public static class UndoHistory
    {
        // How many operations the records make.
        public static int Operations(IList<int> groups)
        {
            int count = 0;
            var seen = new HashSet<int>();
            foreach (int group in groups)
                if (group == 0 || seen.Add(group)) count++;
            return count;
        }

        // The records (their indices, ascending) to drop so that at most 'max'
        // operations stay: the oldest operations, each whole (all its records,
        // wherever they are), never one in part.
        public static List<int> Evict(IList<int> groups, int max)
        {
            var drop = new List<int>();
            var kept = new List<int>();            // indices still in
            for (int i = 0; i < groups.Count; i++) kept.Add(i);
            while (true)
            {
                var left = new List<int>();
                foreach (int i in kept) left.Add(groups[i]);
                if (Operations(left) <= max || kept.Count == 0) break;
                int oldest = groups[kept[0]];
                if (oldest == 0)
                {
                    drop.Add(kept[0]);
                    kept.RemoveAt(0);
                    continue;
                }
                for (int k = kept.Count - 1; k >= 0; k--)
                    if (groups[kept[k]] == oldest)
                    {
                        drop.Add(kept[k]);
                        kept.RemoveAt(k);
                    }
            }
            drop.Sort();
            return drop;
        }

        // The records (indices, newest first) one undo removes: the newest
        // record, and with it every record of its group.
        public static List<int> Newest(IList<int> groups)
        {
            var undo = new List<int>();
            if (groups.Count == 0) return undo;
            int group = groups[groups.Count - 1];
            if (group == 0)
            {
                undo.Add(groups.Count - 1);
                return undo;
            }
            for (int i = groups.Count - 1; i >= 0; i--)
                if (groups[i] == group) undo.Add(i);
            return undo;
        }
    }
}
