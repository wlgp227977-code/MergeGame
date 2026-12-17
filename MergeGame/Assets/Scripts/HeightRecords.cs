using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

/// <summary>
/// 최고 높이 갱신 기록 (#97). BEST HEIGHT를 넘을 때마다 목록 맨 앞(최상단)에 남기고, 달성한 날짜·시각을 함께 둔다.
/// 한 판 안에서 여러 번 넘으면 그 판의 한 줄을 최신 높이·시각으로 고친다 (블록이 쌓일 때마다 줄이 늘지 않게).
/// PlayerPrefs에 JSON으로 저장해 게임을 다시 켜도 남는다. RECORDS 팝업이 읽는다.
/// </summary>
public static class HeightRecords
{
    public const string RecordsKey = "MergeGame.HeightRecords";
    const string TimeFormat = "yyyy-MM-dd HH:mm:ss";
    const int MaxEntries = 100;

    [Serializable]
    public class Entry
    {
        public float height;
        /// <summary>달성한 현지 시각 (yyyy-MM-dd HH:mm:ss). 기록 기능 이전의 최고 높이는 비어 있다.</summary>
        public string achievedAt;

        public bool HasTime => !string.IsNullOrEmpty(achievedAt);
    }

    [Serializable]
    class SaveData
    {
        public List<Entry> entries = new List<Entry>();
    }

    static SaveData data;

    /// <summary>최신 기록이 먼저 오는 목록.</summary>
    public static IReadOnlyList<Entry> Entries
    {
        get { EnsureLoaded(); return data.entries; }
    }

    /// <summary>새 최고 높이를 맨 앞에 넣는다. 이번 판의 첫 갱신에서 부른다.</summary>
    public static void Add(float height, DateTime achievedAt)
    {
        EnsureLoaded();
        data.entries.Insert(0, new Entry { height = height, achievedAt = Format(achievedAt) });
        if (data.entries.Count > MaxEntries) data.entries.RemoveRange(MaxEntries, data.entries.Count - MaxEntries);
        Write();
    }

    /// <summary>맨 앞(이번 판) 기록을 더 높은 값과 그 시각으로 고친다.</summary>
    public static void UpdateLatest(float height, DateTime achievedAt)
    {
        EnsureLoaded();
        if (data.entries.Count == 0) { Add(height, achievedAt); return; }
        data.entries[0].height = height;
        data.entries[0].achievedAt = Format(achievedAt);
        Write();
    }

    static string Format(DateTime time) => time.ToString(TimeFormat, CultureInfo.InvariantCulture);

    static void Write() => PlayerPrefs.SetString(RecordsKey, JsonUtility.ToJson(data));

    static void EnsureLoaded()
    {
        if (data != null) return;

        string json = PlayerPrefs.GetString(RecordsKey, "");
        if (!string.IsNullOrEmpty(json))
        {
            try { data = JsonUtility.FromJson<SaveData>(json); }
            catch (ArgumentException) { data = null; }
        }
        if (data == null) data = new SaveData();
        if (data.entries == null) data.entries = new List<Entry>();

        // 기록 기능 이전에 세운 최고 높이는 시각을 모르는 채로 한 줄 남겨 둔다
        if (data.entries.Count == 0)
        {
            float best = PlayerPrefs.GetFloat(HeightSystem.BestHeightKey, 0f);
            if (best > 0f)
            {
                data.entries.Add(new Entry { height = best, achievedAt = "" });
                Write();
            }
        }
    }

    // 도메인 리로드를 끈 에디터에서도 플레이할 때마다 저장값부터 다시 읽게 한다
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => data = null;
}
