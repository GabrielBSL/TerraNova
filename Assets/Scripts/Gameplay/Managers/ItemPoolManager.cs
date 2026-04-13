using System;
using System.Collections.Generic;
using System.Linq;
using TNova.Gameplay.Environment;
using UnityEngine;

namespace TNova.Gameplay.Managers
{
    public static class ItemPoolManager
    {
        private struct RarityValues
        {
            public Rarity rarity;
            public int weight;
            public Color color;
        };

        /*
         * Defined weight for each rarity
         * 
         * standard: 50
         * robust: 30
         * exceptional: 15
         * anomaly: 4
         * apex: 1
         */
        private static List<RarityValues> _rarityValues = new List<RarityValues>();

        private static List<Item> _items;
        private static List<Item> _loadedUniqueItems = new List<Item>();
        private static bool _loaded;

        private static void LoadValues()
        {
            _items = Resources.LoadAll<Item>("Prefabs").ToList();
            _items.RemoveAll(i => !i.GetInItemPool());

            AddToRarityValues(Rarity.standard, 50, Color.gray);
            AddToRarityValues(Rarity.robust, 30, Color.blue);
            AddToRarityValues(Rarity.exceptional, 15, Color.green);
            AddToRarityValues(Rarity.anomaly, 4, Color.orange);
            AddToRarityValues(Rarity.apex, 1, Color.red);
        }
        private static void AddToRarityValues(Rarity newRarity, int newWeight, Color newColor)
        {
            if(_rarityValues.Any(i => i.rarity == newRarity))
            {
                return;
            }

            _rarityValues.Add(new RarityValues() { rarity = newRarity, weight = newWeight, color = newColor });
        }

        /// <summary>
        /// Get item from the list of available items, you can pass itemType, itemPool and minimumRarity to be even more specific
        /// </summary>
        /// <param name="itemType"></param>
        /// <param name="itemPool"></param>
        /// <param name="minimumRarity"></param>
        /// <returns></returns>
        public static Item GetItem(ItemType itemType = ItemType.any, ItemPool itemPool = ItemPool.any, Rarity minimumRarity = Rarity.standard)
        {
            if(_items == null)
            {
                LoadValues();
            }

            Rarity selectedRarity = ChooseRarityAtRandom(minimumRarity);
            Item selectedItem = ChooseItemAtRandom(itemType, itemPool, selectedRarity);

            return selectedItem;
        }

        private static Rarity ChooseRarityAtRandom(Rarity minimumRarity)
        {
            List<RarityValues> validRarities = new List<RarityValues>();
            int maxWeight = 0;
            bool foundRarity = false;

            for (int i = 0; i < _rarityValues.Count; i++)
            {
                if (_rarityValues[i].rarity == minimumRarity)
                {
                    foundRarity = true;
                }
                if (foundRarity)
                {
                    validRarities.Add(_rarityValues[i]);
                    maxWeight += _rarityValues[i].weight;
                }
            }

            //Very specific case when the rarity searched was not attributed in the _rarityValues
            if(maxWeight == 0)
            {
                return _rarityValues[0].rarity;
            }

            int randomWeight = UnityEngine.Random.Range(0, maxWeight);
            for(int i = 0; i < validRarities.Count; i++)
            {
                randomWeight -= validRarities[i].weight;
                if(randomWeight < 0)
                {
                    return validRarities[i].rarity;
                }
            }

            //In theory, the code should never reach this point of the function
            return _rarityValues[0].rarity;
        }

        private static Item ChooseItemAtRandom(ItemType itemType, ItemPool itemPool, Rarity initialRarity)
        {
            List<Rarity> raritySearchOrder = new List<Rarity>();
            int rarityIndex = _rarityValues.FindIndex(0, _rarityValues.Count, i => i.rarity == initialRarity);

            //Fallback case when there is no available item from a
            for (int i = rarityIndex; i < _rarityValues.Count; i++)
            {
                raritySearchOrder.Add(_rarityValues[i].rarity);
            }
            for (int i = rarityIndex-1; i >= 0; i--)
            {
                raritySearchOrder.Add(_rarityValues[i].rarity);
            }

            foreach (Rarity rarity in raritySearchOrder)
            {
                //Search for items that matches the specified conditions, ignore conditions if itemType or itemPool is any
                List<Item> elegibleItems = _items.FindAll(i => i.GetRarity() == rarity &&
                    (itemType == ItemType.any || i.GetItemType() == itemType) &&
                    (itemPool == ItemPool.any || i.GetItemPool() == itemPool));

                HashSet<Item> setLoadedUniqueItems = new HashSet<Item>(_loadedUniqueItems);
                elegibleItems.RemoveAll(item => setLoadedUniqueItems.Contains(item));

                if (elegibleItems.Count == 0)
                {
                    continue;
                }

                int randomItemIndex = UnityEngine.Random.Range(0, elegibleItems.Count);
                if (!elegibleItems[randomItemIndex].GetIsRepeatable())
                {
                    _loadedUniqueItems.Add(elegibleItems[randomItemIndex]);
                }

                return elegibleItems[randomItemIndex];
            }

            //No available items found, returning the first value
            return _items[0];
        }
    }
}