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
using SaltboxGames.Core.Services;
using SaltboxGames.Core.Shims;
using SaltboxGames.Unity.Services;
using UnityEngine;

#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace SaltboxGames.Unity.SceneLoading
{
    [RequireComponent(typeof(MonoServiceScope))]
    public class SceneRoot : MonoBehaviour
    {
        internal event Action Completed;

#if ODIN_INSPECTOR
        [ShowInInspector, ReadOnly]
#endif
        private SafeGuid sceneInstanceId;

        public SafeGuid SceneInstanceId
        {
            get => sceneInstanceId;
            internal set => sceneInstanceId = value;
        }

        private MonoServiceScope serviceScope;
        public IServiceScope Services => (serviceScope ??= GetComponent<MonoServiceScope>());
        
        protected void Complete()
        {
            Completed?.Invoke();
        }

        protected internal virtual ValueTask Initialize() => default;
        protected internal virtual ValueTask TransitionIn() => default;

        protected internal virtual void SceneStart()
        {
        }

        protected internal virtual void SceneStop()
        {
        }

        protected internal virtual ValueTask TransitionOut() => default;
        protected internal virtual ValueTask Shutdown() => default;
    }
}
