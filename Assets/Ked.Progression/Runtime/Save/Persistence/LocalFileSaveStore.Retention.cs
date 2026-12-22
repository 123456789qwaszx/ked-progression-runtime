using System;
using System.IO;

namespace Ked.Progression.Save
{
    public sealed partial class LocalFileSaveStore
    {
        // 현재 회차와 되돌릴 직전 회차를 남긴다. 수동 슬롯은 독립 본문을 가지므로 원본 회차를 붙잡지 않는다.
        public int CollectUnusedPlaythroughs()
        {
            var pointer = ReadActive();
            string active = pointer.ActiveId;
            if (pointer.PreserveOrphans || string.IsNullOrEmpty(active) || !File.Exists(PathOf(active)))
                return 0;

            // 캐시만으로 판단하면 디스크의 유일한 정상 회차를 지울 수 있다.
            var file = Read<PlaythroughFile>(PathOf(active));
            SaveDataValidator.ValidatePlaythrough(file, active, allowMissingContentVersion: true);
            int removed = 0;

            foreach (string id in ListPlaythroughIds())
            {
                if (id == active || id == pointer.PreviousId) continue;

                PlaythroughSession session = Open(id);
                File.Delete(PathOf(id));
                session.Close();
                _sessions.Remove(id);
                removed++;
            }

            CollectSaveSlotFiles();
            return removed;
        }
    }
}
