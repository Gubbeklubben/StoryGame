using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace api.DAL;

// https://learn.microsoft.com/en-us/ef/core/modeling/value-comparers?tabs=ef5
public class EnvironmentValueComparer()
    : ValueComparer<Dictionary<string, bool>>(
        // Equality
        (d1, d2) => (d1 == null && d2 == null) ||
                    (d1 != null && d2 != null && EnvironmentsEqual(d1, d2)),
        // Hash    
        d => d.Aggregate(0, (a, v) => 
            HashCode.Combine(a, v.Key.GetHashCode(), v.Value.GetHashCode())),
        
        // Snapshot
        d => new Dictionary<string, bool>(d))
{
    private static bool EnvironmentsEqual(
        Dictionary<string, bool> env1, 
        Dictionary<string, bool> env2)
    {
        if (env1.Count != env2.Count)
            return false;
        
        foreach (var entry in env1)
        {
            if (!env2.TryGetValue(entry.Key, out var env2Value))
                return false;
            if (!env2Value == entry.Value)
                return false;
        }
        return true;
    }
}