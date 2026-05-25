using System;
using UnityEngine;

[Serializable]
public struct ItemCatalogEntry
{

    public string id;

    public string displayName;

    public int maxStack;

    public ItemType category;

    public Sprite icon;

    public Color iconTint;

}