// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;
using System.Collections.Generic;

namespace Depra.Sound
{
	public abstract class RoutedAudioMixer<TRoute> : IAudioMixer
	{
		private readonly HashSet<AudioChannelId> _paused = new();
		private readonly IReadOnlyDictionary<AudioChannelId, TRoute[]> _channels;

		protected RoutedAudioMixer(IReadOnlyDictionary<AudioChannelId, TRoute[]> channels)
		{
			_channels = channels ?? throw new ArgumentNullException(nameof(channels));

			var usedRoutes = new HashSet<TRoute>();
			foreach (var (channel, routes) in channels)
			{
				if (routes == null || routes.Length == 0)
				{
					throw new ArgumentException($"Audio channel '{channel}' has no routes.", nameof(channels));
				}

				foreach (var route in routes)
				{
					if (route == null || !usedRoutes.Add(route))
					{
						throw new ArgumentException(
							$"Route '{route}' of audio channel '{channel}' is null or already used.", nameof(channels));
					}
				}
			}
		}

		public bool IsPaused(AudioChannelId channel)
		{
			RoutesOf(channel);
			return _paused.Contains(channel);
		}

		public void Pause(AudioChannelId channel)
		{
			var routes = RoutesOf(channel);
			if (_paused.Add(channel))
			{
				SetPaused(routes, true);
			}
		}

		public void Resume(AudioChannelId channel)
		{
			var routes = RoutesOf(channel);
			if (_paused.Remove(channel))
			{
				SetPaused(routes, false);
			}
		}

		public void Stop(AudioChannelId channel)
		{
			foreach (var route in RoutesOf(channel))
			{
				StopRoute(route);
			}
		}

		protected abstract void SetRoutePaused(TRoute route, bool paused);

		protected abstract void StopRoute(TRoute route);

		private void SetPaused(TRoute[] routes, bool paused)
		{
			foreach (var route in routes)
			{
				SetRoutePaused(route, paused);
			}
		}

		private TRoute[] RoutesOf(AudioChannelId channel) => _channels.TryGetValue(channel, out var routes)
			? routes
			: throw new ArgumentException($"Audio channel '{channel}' is not configured.", nameof(channel));
	}
}
