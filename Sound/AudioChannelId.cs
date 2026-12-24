// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;
using System.Runtime.CompilerServices;

namespace Depra.Sound
{
	public readonly struct AudioChannelId : IEquatable<AudioChannelId>
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(AudioChannelId left, AudioChannelId right) => left.Equals(right);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(AudioChannelId left, AudioChannelId right) => !left.Equals(right);

		public readonly string Name;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public AudioChannelId(string name) => Name = name;

		public bool Equals(AudioChannelId other) => Name == other.Name;
		public override bool Equals(object obj) => obj is AudioChannelId other && Equals(other);
		public override int GetHashCode() => Name?.GetHashCode() ?? 0;
		public override string ToString() => Name ?? string.Empty;
	}
}
