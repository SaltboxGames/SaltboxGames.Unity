// SPDX-License-Identifier: MPL-2.0
/*
 * Copyright (c) 2026 Saltbox Games Cooperative
 *
 * This Source Code Form is subject to the terms of the Mozilla Public
 * License, v. 2.0. If a copy of the MPL was not distributed with this
 * file, You can obtain one at https://mozilla.org/MPL/2.0/.
 */

using System.Threading.Tasks;

namespace SaltboxGames.Unity.Overlays
{
    public interface IOverlay
    {
        ValueTask TransitionIn();
        ValueTask TransitionOut();
    }
    
    public interface IOverlay<in T>
    {
        ValueTask TransitionIn(T value);
        ValueTask TransitionOut();
    }
}
