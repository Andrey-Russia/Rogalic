using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rogalik
{
    public sealed class RoomDirector : MonoBehaviour
    {
        [SerializeField] private CombatRoom[] _rooms;
        [SerializeField] private CombatActor _player;
        [SerializeField] private PlayerContext _context;
        [SerializeField] private CameraFollow _camera;
        [SerializeField] private ProjectilePool[] _projectilePools;
        [SerializeField] private bool _shuffleCombatBlocks = true;
        private CombatRoom[] _order;
        private int _index = -1;
        public event Action ProgressChanged;
        public event Action Completed;
        public int ClearedCombatRooms { get; private set; }
        public int TotalCombatRooms { get; private set; }

        public void Begin()
        {
            if (_rooms.Length == 0) throw new InvalidOperationException("Assign rooms in RoomDirector.");
            var unique = new HashSet<CombatRoom>();
            _order = (CombatRoom[])_rooms.Clone();
            foreach (CombatRoom room in _order)
            {
                if (room == null || !unique.Add(room)) throw new InvalidOperationException("Rooms must be assigned and unique.");
                room.Prepare();
                room.Cleared += HandleCleared;
                if (room.CountsAsCombat && !room.IsBoss) TotalCombatRooms++;
            }
            if (_shuffleCombatBlocks) ShuffleBlocks();
            EnterNext();
        }

        public void Advance()
        {
            if (_index < 0 || _index >= _order.Length || !_order[_index].IsCleared) return;
            _order[_index].Leave();
            EnterNext();
        }

        private void EnterNext()
        {
            foreach (ProjectilePool pool in _projectilePools) pool.Clear();
            if (++_index >= _order.Length) { Completed?.Invoke(); return; }
            CombatRoom room = _order[_index];
            _player.Body.linearVelocity = Vector2.zero;
            _player.Body.position = room.SpawnPosition;
            _player.transform.position = new Vector3(room.SpawnPosition.x, room.SpawnPosition.y, _player.transform.position.z);
            Physics2D.SyncTransforms();
            _camera.Snap();
            room.Enter();
            ProgressChanged?.Invoke();
        }

        private void HandleCleared(CombatRoom room)
        {
            if (room.CountsAsCombat)
            {
                _context.NotifyRoomCleared();
                if (!room.IsBoss) ClearedCombatRooms++;
            }
            ProgressChanged?.Invoke();
        }

        private void ShuffleBlocks()
        {
            int start = 0;
            while (start < _order.Length)
            {
                if (!_order[start].CountsAsCombat || _order[start].IsBoss) { start++; continue; }
                int end = start;
                while (end < _order.Length && _order[end].CountsAsCombat && !_order[end].IsBoss) end++;
                for (int index = end - 1; index > start; index--)
                {
                    int other = UnityEngine.Random.Range(start, index + 1);
                    (_order[index], _order[other]) = (_order[other], _order[index]);
                }
                start = end;
            }
        }

        private void OnDestroy()
        {
            if (_order == null) return;
            foreach (CombatRoom room in _order) if (room != null) room.Cleared -= HandleCleared;
        }
    }
}
