namespace MySNMod.AccessAllStorages.AAS;

internal readonly struct Capacity
{
	public readonly int Use;

	public readonly int Total;

	public bool IsEmpty => Use == 0;

	public bool IsFull => Use == Total;

	public Capacity(int use, int total)
	{
		Use = use;
		Total = total;
	}

	public static Capacity operator +(Capacity a, Capacity b)
	{
		return new Capacity(a.Use + b.Use, a.Total + b.Total);
	}
}
