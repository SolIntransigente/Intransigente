using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dazed.Vitals
{
    public enum KeyCombinationType
    {
        And,
        Or,
    }
    public readonly struct KeyCombination
    {
        private readonly KeyCombinationType _kCT;
        private readonly GeneralKey[] _k;

        public bool KeysDown()
        {
            int count = 0;
            foreach(GeneralKey key in _k)
            {
                if (key.IsKeyDown())
                    if (_kCT == KeyCombinationType.Or)
                        return true;
                    else if (_kCT == KeyCombinationType.And)
                        count++;
            }
            return count == _k.Length;
        }
        public bool KeysUp()
        {
            int count = 0;
            foreach (GeneralKey key in _k)
            {
                if (key.IsKeyUp())
                    if (_kCT == KeyCombinationType.Or)
                        return true;
                    else if (_kCT == KeyCombinationType.And)
                        count++;
            }
            return count == _k.Length;
        }
        /// <summary>
        /// <seealso cref="KeysReleased"/> function is not affected by the <seealso cref="KeyCombinationType"/> as it would be difficult
        /// to detect both keys being released at the same time.
        /// </summary>
        /// <returns></returns>
        public bool KeysReleased()
        {
            foreach (GeneralKey key in _k)
            {
                if (key.WasKeyJustPressed())
                    return true;
            }
            return false;
        }

        public bool FirstHoldSecondPressed()
        {
            if(_k.Length != 2) return false;
            return _k[0].IsKeyDown() && _k[1].WasKeyJustPressed();
        }

        public KeyCombination(GeneralKey[] keys, KeyCombinationType keyCombination = KeyCombinationType.And)
        {
            if (keys.Length == 1)
                Scriptorium.Warn("Key combination structure should not be used for single key triggers", Input.logDom);
            _kCT = keyCombination;
            _k = keys;
        }

        public KeyCombination(GeneralKey key0, GeneralKey key1, KeyCombinationType keyCombination = KeyCombinationType.And)
        {
            _kCT = keyCombination;
            _k = [key0, key1];
        }
    }
}
