using System;
#if FEATURE_RANDOM_GENERIC
using System.Numerics;
#endif
using Testably.Abstractions.Helpers;
using Testably.Abstractions.RandomSystem;
using Testably.Abstractions.Testing.Helpers;
using static Testably.Abstractions.Testing.RandomProvider;

namespace Testably.Abstractions.Testing.RandomSystem;

/// <summary>
///     A mocked random generator.
/// </summary>
internal sealed class RandomMock : IRandom
{
	private readonly Generator<byte[]>? _byteGenerator;
	private readonly Generator<double>? _doubleGenerator;
	private readonly Generator<int>? _intGenerator;
	private readonly IRandom _random;

#pragma warning disable MA0202 // Branches differ only in XML doc comments
#if FEATURE_RANDOM_ADVANCED
	/// <summary>
	///     Initializes a new instance of <see cref="RandomMock" /> which allows specifying explicit generators:<br />
	///     - <paramref name="intGenerator" />: The generator for <see langword="int" /> values.
	///     - <paramref name="longGenerator" />: The generator for <see langword="long" /> values.
	///     - <paramref name="singleGenerator" />: The generator for <see langword="float" /> values.
	///     - <paramref name="doubleGenerator" />: The generator for <see langword="double" /> values.
	///     - <paramref name="byteGenerator" />: The generator for <c>byte[]</c> values.
	/// </summary>
#else
	/// <summary>
	///     Initializes a new instance of <see cref="RandomMock" /> which allows specifying explicit generators:<br />
	///     - <paramref name="intGenerator" />: The generator for <see langword="int" /> values.
	///     - <paramref name="doubleGenerator" />: The generator for <see langword="double" /> values.
	///     - <paramref name="byteGenerator" />: The generator for <c>byte[]</c> values.
	/// </summary>
#endif
#pragma warning restore MA0202
	public RandomMock(
		int seed = SharedSeed,
		Generator<int>? intGenerator = null,
#if FEATURE_RANDOM_ADVANCED
		Generator<long>? longGenerator = null,
		Generator<float>? singleGenerator = null,
#endif
		Generator<double>? doubleGenerator = null,
		Generator<byte[]>? byteGenerator = null)
	{
		_byteGenerator = byteGenerator;
		_doubleGenerator = doubleGenerator;
		_intGenerator = intGenerator;
#if FEATURE_RANDOM_ADVANCED
		_longGenerator = longGenerator;
		_singleGenerator = singleGenerator;
#endif
		if (seed != SharedSeed)
		{
			#pragma warning disable S2245 // The mock has to mirror `System.Random`, which is not meant for cryptography.
			_random = new RandomWrapper(new Random(seed));
			#pragma warning restore S2245
		}
		else
		{
			_random = RandomFactory.Shared;
		}
	}

	#region IRandom Members

#if FEATURE_RANDOM_STRINGS
	/// <inheritdoc cref="IRandom.GetHexString(int, bool)" />
	public string GetHexString(int stringLength, bool lowercase = false)
	{
		char[] choices = lowercase
			? "0123456789abcdef".ToCharArray()
			: "0123456789ABCDEF".ToCharArray();
		char[] chars = GetItems(choices, stringLength);
		return new string(chars);
	}
#endif

#if FEATURE_RANDOM_STRINGS
	/// <inheritdoc cref="IRandom.GetHexString(Span{char}, bool)" />
	public void GetHexString(Span<char> destination, bool lowercase = false)
	{
		char[] choices = lowercase
			? "0123456789abcdef".ToCharArray()
			: "0123456789ABCDEF".ToCharArray();
		for (int i = 0; i < destination.Length; i++)
		{
			destination[i] = choices[Next(choices.Length)];
		}
	}
#endif

#if FEATURE_RANDOM_ITEMS
	/// <inheritdoc cref="IRandom.GetItems{T}(ReadOnlySpan{T}, Span{T})" />
	public void GetItems<T>(ReadOnlySpan<T> choices, Span<T> destination)
	{
		if (choices.IsEmpty)
		{
			throw ExceptionFactory.SpanMayNotBeEmpty(nameof(choices));
		}

		for (int i = 0; i < destination.Length; i++)
		{
			destination[i] = choices[Next(choices.Length)];
		}
	}
#endif

#if FEATURE_RANDOM_ITEMS
	/// <inheritdoc cref="IRandom.GetItems{T}(T[], int)" />
	public T[] GetItems<T>(T[] choices, int length)
	{
		ArgumentNullException.ThrowIfNull(choices);
		return GetItems(new ReadOnlySpan<T>(choices), length);
	}
#endif

#if FEATURE_RANDOM_ITEMS
	/// <inheritdoc cref="IRandom.GetItems{T}(ReadOnlySpan{T}, int)" />
	public T[] GetItems<T>(ReadOnlySpan<T> choices, int length)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(length);

		T[] items = new T[length];
		GetItems(choices, items.AsSpan());
		return items;
	}
#endif

#if FEATURE_RANDOM_STRINGS
	/// <inheritdoc cref="IRandom.GetString(ReadOnlySpan{char}, int)" />
	public string GetString(ReadOnlySpan<char> choices, int length)
	{
		char[] chars = GetItems(choices, length);
		return new string(chars);
	}
#endif

	/// <inheritdoc cref="IRandom.Next()" />
	public int Next()
		=> _intGenerator?.GetNext() ?? _random.Next();

	/// <inheritdoc cref="IRandom.Next(int)" />
	public int Next(int maxValue)
		=> Math.Min(
			_intGenerator?.GetNext() ?? _random.Next(maxValue),
			maxValue - 1);

	/// <inheritdoc cref="IRandom.Next(int, int)" />
	public int Next(int minValue, int maxValue)
		=> Math.Min(
			Math.Max(
				_intGenerator?.GetNext() ?? _random.Next(minValue, maxValue),
				minValue),
			maxValue - 1);

#if FEATURE_RANDOM_GENERIC
	/// <inheritdoc cref="IRandom.NextBinaryFloat{T}()" />
	public T NextBinaryFloat<T>()
		where T : IBinaryFloatingPointIeee754<T>
	{
		if (typeof(T) == typeof(float) && _singleGenerator != null)
		{
			return (T)(object)_singleGenerator.GetNext();
		}

		if (typeof(T) == typeof(double) && _doubleGenerator != null)
		{
			return (T)(object)_doubleGenerator.GetNext();
		}

		return _random.NextBinaryFloat<T>();
	}
#endif

	/// <inheritdoc cref="IRandom.NextBytes(byte[])" />
	public void NextBytes(byte[] buffer)
	{
		if (_byteGenerator != null)
		{
			byte[] bytes = _byteGenerator.GetNext();
			Array.Copy(bytes, buffer, Math.Min(bytes.Length, buffer.Length));
		}
		else
		{
			_random.NextBytes(buffer);
		}
	}

#if FEATURE_SPAN
	/// <inheritdoc cref="IRandom.NextBytes(Span{byte})" />
	public void NextBytes(Span<byte> buffer)
	{
		if (_byteGenerator != null)
		{
			byte[] bytes = _byteGenerator.GetNext();
			bytes.AsSpan().Slice(0, Math.Min(bytes.Length, buffer.Length))
				.CopyTo(buffer);
		}
		else
		{
			_random.NextBytes(buffer);
		}
	}
#endif

	/// <inheritdoc cref="IRandom.NextDouble()" />
	public double NextDouble()
		=> _doubleGenerator?.GetNext() ?? _random.NextDouble();

#if FEATURE_RANDOM_ADVANCED
	/// <inheritdoc cref="IRandom.NextInt64()" />
	public long NextInt64()
		=> _longGenerator?.GetNext() ?? _random.NextInt64();
#endif

#if FEATURE_RANDOM_ADVANCED
	/// <inheritdoc cref="IRandom.NextInt64(long)" />
	public long NextInt64(long maxValue)
		=> Math.Min(
			_longGenerator?.GetNext() ?? _random.NextInt64(maxValue),
			maxValue - 1);
#endif

#if FEATURE_RANDOM_ADVANCED
	/// <inheritdoc cref="IRandom.NextInt64(long, long)" />
	public long NextInt64(long minValue, long maxValue)
		=> Math.Min(
			Math.Max(
				_longGenerator?.GetNext() ?? _random.NextInt64(minValue, maxValue),
				minValue),
			maxValue - 1);
#endif

#if FEATURE_RANDOM_GENERIC
	/// <inheritdoc cref="IRandom.NextInteger{T}()" />
	public T NextInteger<T>()
		where T : IBinaryInteger<T>, IMinMaxValue<T>
	{
		if (typeof(T) == typeof(int) && _intGenerator != null)
		{
			return (T)(object)_intGenerator.GetNext();
		}

		if (typeof(T) == typeof(long) && _longGenerator != null)
		{
			return (T)(object)_longGenerator.GetNext();
		}

		return _random.NextInteger<T>();
	}
#endif

#if FEATURE_RANDOM_GENERIC
	/// <inheritdoc cref="IRandom.NextInteger{T}(T)" />
	public T NextInteger<T>(T maxValue)
		where T : IBinaryInteger<T>
	{
		if (typeof(T) == typeof(int) && _intGenerator != null)
		{
			return (T)(object)Next((int)(object)maxValue);
		}

		if (typeof(T) == typeof(long) && _longGenerator != null)
		{
			return (T)(object)NextInt64((long)(object)maxValue);
		}

		return _random.NextInteger(maxValue);
	}
#endif

#if FEATURE_RANDOM_GENERIC
	/// <inheritdoc cref="IRandom.NextInteger{T}(T, T)" />
	public T NextInteger<T>(T minValue, T maxValue)
		where T : IBinaryInteger<T>
	{
		if (typeof(T) == typeof(int) && _intGenerator != null)
		{
			return (T)(object)Next((int)(object)minValue, (int)(object)maxValue);
		}

		if (typeof(T) == typeof(long) && _longGenerator != null)
		{
			return (T)(object)NextInt64((long)(object)minValue, (long)(object)maxValue);
		}

		return _random.NextInteger(minValue, maxValue);
	}
#endif

#if FEATURE_RANDOM_ADVANCED
	/// <inheritdoc cref="IRandom.NextSingle()" />
	public float NextSingle()
		=> _singleGenerator?.GetNext() ?? _random.NextSingle();
#endif

#if FEATURE_RANDOM_ITEMS
	/// <inheritdoc cref="IRandom.Shuffle{T}(T[])" />
	public void Shuffle<T>(T[] values)
	{
		ArgumentNullException.ThrowIfNull(values);
		Shuffle(values.AsSpan());
	}
#endif

#if FEATURE_RANDOM_ITEMS
	/// <inheritdoc cref="IRandom.Shuffle{T}(Span{T})" />
	public void Shuffle<T>(Span<T> values)
	{
		int n = values.Length;

		for (int i = 0; i < n; i++)
		{
			int j = Next(i, n);

			if (j != i)
			{
				(values[i], values[j]) = (values[j], values[i]);
			}
		}
	}
#endif

	#endregion

#if FEATURE_RANDOM_ADVANCED
	private readonly Generator<long>? _longGenerator;
	private readonly Generator<float>? _singleGenerator;
#endif
}
