namespace SmartMedPharmacy.Models.Interfaces;

/// <summary>
/// A contract for a service that can search a collection of <typeparamref name="T"/> items.
/// It is generic (<c>&lt;T&gt;</c>) so the same contract could search medicines, customers or
/// anything else. <see cref="Services.MedicineSearchService"/> implements it for medicines
/// (Phase 8), exposing both a flexible linear search and a faster binary search.
/// </summary>
/// <typeparam name="T">The type of item being searched.</typeparam>
public interface ISearchable<T>
{
    /// <summary>
    /// Walks the whole collection comparing each item against <paramref name="keyword"/>
    /// (partial, case-insensitive). O(n); works on unsorted data and matches substrings.
    /// </summary>
    List<T> LinearSearch(string keyword);

    /// <summary>
    /// Performs a binary search for an exact match on a pre-sorted field. O(log n); requires
    /// the data to be sorted first and only finds exact matches.
    /// </summary>
    List<T> BinarySearchSorted(string sortedField, string target);
}
