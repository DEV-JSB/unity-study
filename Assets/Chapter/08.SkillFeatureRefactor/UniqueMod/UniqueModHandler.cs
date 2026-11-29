using System;
using System.Collections.Generic;


namespace SkillFeatureStudy
{
    // 유니크 모드 관리자 (static). 두 가지를 맡는다.
    // 1. 장비 → 유니크 모드 객체: 장비를 끼면 표에서 그 유니크 줄을 찾아 UniqueModFactory 로 조립하고 붙이고(Attach), 빼면 뗀다(Detach)
    // 2. 사용 기록: 영웅 키 → 유니크 종류 → 이번 스테이지 사용 횟수. 스테이지가 시작되면 비운다
    // 장비가 하나도 없어도 살아 있어서, 장비를 다 뺀 사이에 스테이지가 바뀌어도 기록 비우기를 놓치지 않는다.
    // Initialize 는 게임 시작 때 유니크 표(SO)와 함께 한 번 부른다 (실습에서는 검사기가 그 자리를 대신한다).
    public static class UniqueModHandler
    {
        private static Dictionary<int, Dictionary<ulong, UniqueMod>> _heroEquippedUniqueMod = new();

        // 영웅 키 → (유니크 종류 → 이번 스테이지 사용 횟수)
        private static Dictionary<int, Dictionary<EUniqueType, int>> _uniqueActivatedHistory = new();

        private static UniqueModTableSO _uniqueModTable;


        public static void Initialize(UniqueModTableSO uniqueModTable)
        {
            _uniqueModTable = uniqueModTable;
            Stage.OnStageStart.Subscribe(ResetActivateHistory);
        }

        private static void ResetActivateHistory(Stage stage)
        {
            _uniqueActivatedHistory.Clear();
        }
        
        
        
        
        
        public static int GetActivateHistory(int heroKey, EUniqueType uniqueType)
        {
            _uniqueActivatedHistory.TryGetValue(heroKey, out Dictionary<EUniqueType, int> uniqueMods);
            if (uniqueMods == null)
            {
                return -1;
            }

            return uniqueMods.GetValueOrDefault(uniqueType, -1);
        }

        public static void RegisterActivateHistory(int heroKey, EUniqueType uniqueType, int count)
        {
            _uniqueActivatedHistory.TryAdd(heroKey, new Dictionary<EUniqueType, int>());
            if (!_uniqueActivatedHistory[heroKey].TryAdd(uniqueType, count))
            {
                _uniqueActivatedHistory[heroKey][uniqueType] += count;
            }
        }


        public static void UnEquipUniqueMod(int heroKey, ulong itemUniqueId)
        {
            if (_heroEquippedUniqueMod.TryGetValue(heroKey, out Dictionary<ulong, UniqueMod> uniqueMods))
            {
                if (uniqueMods.TryGetValue(itemUniqueId, out UniqueMod uniqueMod))
                {
                    uniqueMod.Detach();
                    uniqueMods.Remove(itemUniqueId);
                }
            }
        }

        // 줄 찾기 → 조립 → 붙이기 → 기록. 줄이 없거나 표 값이 잘못되면 예외가 나서 Attach 전에 멈춘다 (반쯤 장착된 유니크가 남지 않는다)
        public static void EquipUniqueMod(Hero hero, ulong itemUniqueId, EUniqueType uniqueType)
        {
            UniqueModRowData uniqueModRow = FindUniqueModRow(uniqueType);
            UniqueMod uniqueMod = UniqueModFactory.Create(hero, uniqueModRow);

            uniqueMod.Attach();
            _heroEquippedUniqueMod.TryAdd(hero.HeroKey, new());
            _heroEquippedUniqueMod[hero.HeroKey].TryAdd(itemUniqueId, uniqueMod);
        }

        private static UniqueModRowData FindUniqueModRow(EUniqueType uniqueType)
        {
            if (_uniqueModTable == null)
            {
                throw new InvalidOperationException("유니크 표가 없다. UniqueModHandler.Initialize(표) 를 먼저 불러야 한다");
            }

            foreach (UniqueModRowData uniqueModRow in _uniqueModTable.Rows)
            {
                if (uniqueModRow.UniqueType == uniqueType)
                {
                    return uniqueModRow;
                }
            }

            throw new KeyNotFoundException($"유니크 표에 {uniqueType} 줄이 없다");
        }
        
        
        /*public static void EquipUniqueMod(Hero hero, ulong itemUniqueId, EUniqueType uniqueType)
        {
            UniqueModBase uniqueMod = null;

            switch (uniqueType)
            {
                case EUniqueType.SurviveLethalOncePerStage:
                    uniqueMod = new SurviveLethalMod();
                    break;
                case EUniqueType.DamageTakenReduction10:
                    uniqueMod = new DamageTakenReductionMod(0.1f);
                    break;
                case EUniqueType.EveryFifthBaseAttackCritical:
                    uniqueMod = new EveryNthBaseAttackCriticalMod(5);
                    break;
            }

            if (uniqueMod == null)
            {
                return;
            }

            uniqueMod.Attach(hero);
            _heroEquippedUniqueMod.TryAdd(hero.HeroKey, new());
            _heroEquippedUniqueMod[hero.HeroKey].TryAdd(itemUniqueId, uniqueMod);
        }*/
    }
}

