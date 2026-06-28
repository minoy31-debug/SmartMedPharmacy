using SmartMedPharmacy.Models;
using SmartMedPharmacy.Models.Interfaces;

namespace SmartMedPharmacy.Services;

/// <summary>
/// Searches a list of medicines. It implements <see cref="ISearchable{T}"/> and deliberately
/// writes out the search algorithms by hand (rather than just using LINQ) so they can be
/// explained in the coursework essay:
///   • LinearSearch     — a plain loop, O(n), works on unsorted data, matches partial text.
///   • FilterByPriceRange — another linear pass, O(n), keeps items inside a price band.
///   • BinarySearchSorted — sorts by name then halves the search space, O(log n), exact match.
///
/// The service is given the dataset to search (a snapshot of medicines) when it is created.
/// </summary>
public class MedicineSearchService : ISearchable<Medicine>
{
    private readonly List<Medicine> _medicines;

    public MedicineSearchService(IEnumerable<Medicine> medicines)
    {
        _medicines = medicines.ToList();
    }

    /// <summary>
    /// LINEAR SEARCH — time complexity O(n). Walks every medicine once and keeps the ones whose
    /// name OR category contains the keyword (case-insensitive, partial match). This is the right
    /// tool for a "type to filter" box: it works on unsorted data and finds substrings, which a
    /// binary search cannot do. An empty keyword returns everything.
    /// </summary>
    public List<Medicine> LinearSearch(string keyword)
    {
        var results = new List<Medicine>();
        string needle = (keyword ?? string.Empty).Trim().ToLowerInvariant();

        foreach (Medicine medicine in _medicines)
        {
            string name = medicine.Name.ToLowerInvariant();
            string category = (medicine.CategoryName ?? string.Empty).ToLowerInvariant();

            if (needle.Length == 0 || name.Contains(needle) || category.Contains(needle))
                results.Add(medicine);
        }
        return results;
    }

    /// <summary>
    /// RANGE FILTER — time complexity O(n). A second linear pass that keeps medicines whose price
    /// is between <paramref name="min"/> and <paramref name="max"/> (inclusive).
    /// </summary>
    public List<Medicine> FilterByPriceRange(decimal min, decimal max)
    {
        var results = new List<Medicine>();
        foreach (Medicine medicine in _medicines)
        {
            if (medicine.Price >= min && medicine.Price <= max)
                results.Add(medicine);
        }
        return results;
    }

    /// <summary>
    /// BINARY SEARCH — time complexity O(log n). First sorts a copy of the list by name (binary
    /// search requires sorted data), then repeatedly halves the search range to find an EXACT
    /// name match. Faster than linear search, but only works on sorted data and cannot do partial
    /// matches — which is why the live filter uses linear search and this backs an "exact lookup".
    /// The <paramref name="sortedField"/> parameter documents which field we sort/search on; this
    /// implementation supports "Name".
    /// </summary>
    public List<Medicine> BinarySearchSorted(string sortedField, string target)
    {
        var sorted = _medicines
            .OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        int index = BinarySearchByName(sorted, target ?? string.Empty);
        return index >= 0
            ? new List<Medicine> { sorted[index] }
            : new List<Medicine>();
    }

    /// <summary>
    /// The classic binary search: keep a low/high window over the sorted list and look at the
    /// middle each time, discarding the half that cannot contain the target.
    /// </summary>
    private static int BinarySearchByName(List<Medicine> sortedMedicines, string targetName)
    {
        int low = 0;
        int high = sortedMedicines.Count - 1;

        while (low <= high)
        {
            int mid = (low + high) / 2;
            int comparison = string.Compare(sortedMedicines[mid].Name, targetName, StringComparison.OrdinalIgnoreCase);

            if (comparison == 0) return mid;          // found it
            if (comparison < 0) low = mid + 1;        // target is in the upper half
            else high = mid - 1;                      // target is in the lower half
        }
        return -1;                                    // not found
    }
}
