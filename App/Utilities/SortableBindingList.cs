using System.ComponentModel;

namespace MOM.Utilities;

public class SortableBindingList<T> : BindingList<T>
{
	private bool _isSorted;
	private ListSortDirection _sortDirection;
	private PropertyDescriptor? _sortProperty;

	protected override bool SupportsSortingCore => true;
	protected override bool IsSortedCore => _isSorted;
	protected override PropertyDescriptor? SortPropertyCore => _sortProperty;
	protected override ListSortDirection SortDirectionCore => _sortDirection;

	public SortableBindingList() : base() { }

	public SortableBindingList(IList<T> list) : base(list) { }

	protected override void ApplySortCore(PropertyDescriptor prop, ListSortDirection direction)
	{
		if (Items is List<T> list)
		{
			var sorted = direction == ListSortDirection.Ascending
				? list.OrderBy(component => GetValue(prop, component))
				: list.OrderByDescending(component => GetValue(prop, component));

			var result = sorted.ToList();
			list.Clear();

			foreach (var item in result)
			{
				list.Add(item);
			}

			_sortProperty = prop;
			_sortDirection = direction;
			_isSorted = true;

			var e = new ListChangedEventArgs(ListChangedType.Reset, -1);

			OnListChanged(e);
		}
	}

	protected IComparable GetValue(PropertyDescriptor prop, T component)
	{
		var value = prop.GetValue(component);

		if (value is IComparable comparable)
		{
			return comparable;
		}
		else return value?.ToString() ?? string.Empty;
	}

	protected override void RemoveSortCore() => _isSorted = false;
}
