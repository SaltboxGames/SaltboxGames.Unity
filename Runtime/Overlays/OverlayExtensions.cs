// SPDX-License-Identifier: MPL-2.0
/*
 * Copyright (c) 2026 Saltbox Games Cooperative
 *
 * This Source Code Form is subject to the terms of the Mozilla Public
 * License, v. 2.0. If a copy of the MPL was not distributed with this
 * file, You can obtain one at https://mozilla.org/MPL/2.0/.
 */

using System;
using System.Threading.Tasks;

namespace SaltboxGames.Unity.Overlays
{
    public static class OverlayExtensions
    {
        public static Task<TResult> Show<TResult>(this IOverlay overlay, Task<TResult> operation)
        {
            return overlay.Show(() => operation);
        }
        
        public static async Task<TResult> Show<TResult>(this IOverlay overlay, Func<Task<TResult>> operation)
        { 
            await overlay.TransitionIn();
            TResult value;
            try
            {
                value = await operation();
            }
            finally
            {
                await overlay.TransitionOut();
            }
            return value;
        }
        
        public static Task Show(this IOverlay overlay, Task operation)
        {
            return overlay.Show(() => operation);
        }
        
        public static async Task Show(this IOverlay overlay, Func<Task> operation)
        { 
            await overlay.TransitionIn();
            try
            {
                await operation();
            }
            finally
            {
                await overlay.TransitionOut();
            }
        }
        
        public static Task ShowIfSlow(this IOverlay overlay, Func<Task> operation)
        {
            return ShowIfSlow(overlay, operation(), TimeSpan.FromMilliseconds(200));
        }

        public static Task ShowIfSlow(this IOverlay overlay, Func<Task> operation, TimeSpan threshold)
        {
            return ShowIfSlow(overlay, operation(), threshold);
        }

        public static Task ShowIfSlow(this IOverlay overlay, Task operation)
        {
            return ShowIfSlow(overlay, operation, TimeSpan.FromMilliseconds(200));
        }
        
        public static async Task ShowIfSlow(this IOverlay overlay, Task operation, TimeSpan threshold)
        {
            if (operation.IsCompleted)
            {
                await operation;
                return;
            }
            
            if (await Task.WhenAny(operation, Task.Delay(threshold)) == operation)
            {
                await operation;
                return;
            }

            await Show(overlay, operation);
        }
        
        public static Task<TResult> ShowIfSlow<TResult>(this IOverlay overlay, Func<Task<TResult>> operation)
        {
            return ShowIfSlow(overlay, operation(), TimeSpan.FromMilliseconds(200));
        }
        
        public static Task<TResult> ShowIfSlow<TResult>(this IOverlay overlay, Func<Task<TResult>> operation, TimeSpan threshold)
        {
            return ShowIfSlow(overlay, operation(), threshold);
        }

        public static Task<TResult> ShowIfSlow<TResult>(this IOverlay overlay, Task<TResult> operation)
        {
            return ShowIfSlow(overlay, operation, TimeSpan.FromMilliseconds(200));
        }
        
        public static async Task<TResult> ShowIfSlow<TResult>(this IOverlay overlay, Task<TResult> operation, TimeSpan threshold)
        {
            if (operation.IsCompleted)
            {
                return await operation;
            }
            
            if (await Task.WhenAny(operation, Task.Delay(threshold)) == operation)
            {
                return await operation;
            }

            return await Show(overlay, operation);
        }

        public static async Task ShowFor(this IOverlay overlay, TimeSpan timeSpan)
        {
            await overlay.TransitionIn();
            await Task.Delay(timeSpan);
            await overlay.TransitionOut();
        }

        public static Task<TResult> Show<T, TResult>(this IOverlay<T> overlay, T value, Task<TResult> operation)
        {
            return overlay.Show(value, () => operation);
        }

        public static async Task<TResult> Show<T, TResult>(this IOverlay<T> overlay, T value, Func<Task<TResult>> operation)
        {
            await overlay.TransitionIn(value);
            try
            {
                return await operation();
            }
            finally
            {
                await overlay.TransitionOut();
            }
        }

        public static Task Show<T>(this IOverlay<T> overlay, T value, Task operation)
        {
            return overlay.Show(value, () => operation);
        }

        public static async Task Show<T>(this IOverlay<T> overlay, T value, Func<Task> operation)
        {
            await overlay.TransitionIn(value);
            try
            {
                await operation();
            }
            finally
            {
                await overlay.TransitionOut();
            }
        }

        public static Task ShowIfSlow<T>(this IOverlay<T> overlay, T value, Func<Task> operation)
        {
            return overlay.ShowIfSlow(value, operation());
        }

        public static Task ShowIfSlow<T>(this IOverlay<T> overlay, T value, Func<Task> operation, TimeSpan threshold)
        {
            return overlay.ShowIfSlow(value, operation(), threshold);
        }

        public static Task ShowIfSlow<T>(this IOverlay<T> overlay, T value, Task operation)
        {
            return overlay.ShowIfSlow(value, operation, TimeSpan.FromMilliseconds(200));
        }

        public static async Task ShowIfSlow<T>(this IOverlay<T> overlay, T value, Task operation, TimeSpan threshold)
        {
            if (operation.IsCompleted || await Task.WhenAny(operation, Task.Delay(threshold)) == operation)
            {
                await operation;
                return;
            }

            await overlay.Show(value, operation);
        }

        public static Task<TResult> ShowIfSlow<T, TResult>(this IOverlay<T> overlay, T value, Func<Task<TResult>> operation)
        {
            return overlay.ShowIfSlow(value, operation());
        }

        public static Task<TResult> ShowIfSlow<T, TResult>(this IOverlay<T> overlay, T value, Func<Task<TResult>> operation, TimeSpan threshold)
        {
            return overlay.ShowIfSlow(value, operation(), threshold);
        }

        public static Task<TResult> ShowIfSlow<T, TResult>(this IOverlay<T> overlay, T value, Task<TResult> operation)
        {
            return overlay.ShowIfSlow(value, operation, TimeSpan.FromMilliseconds(200));
        }

        public static async Task<TResult> ShowIfSlow<T, TResult>(this IOverlay<T> overlay, T value, Task<TResult> operation, TimeSpan threshold)
        {
            if (operation.IsCompleted || await Task.WhenAny(operation, Task.Delay(threshold)) == operation)
            {
                return await operation;
            }

            return await overlay.Show(value, operation);
        }

        public static async Task ShowFor<T>(this IOverlay<T> overlay, T value, TimeSpan timeSpan)
        {
            await overlay.TransitionIn(value);
            await Task.Delay(timeSpan);
            await overlay.TransitionOut();
        }
    }
}
