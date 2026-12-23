// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Depra.Sound
{
	[DebuggerDisplay("AudioChannelId: {Value}")]
	public readonly struct AudioChannelId : IEquatable<AudioChannelId>
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(AudioChannelId left, AudioChannelId right) => left.Equals(right);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(AudioChannelId left, AudioChannelId right) => !left.Equals(right);

		public readonly int Value;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public AudioChannelId(int value) => Value = value;

		public bool Equals(AudioChannelId other) => Value == other.Value;
		public override bool Equals(object obj) => obj is AudioChannelId other && Equals(other);
		public override int GetHashCode() => Value;
		public override string ToString() => Value.ToString();
	}
}
