using System;

// Token: 0x02000068 RID: 104
public class ItemTemplates
{
	// Token: 0x060003B2 RID: 946 RVA: 0x00005AC7 File Offset: 0x00003CC7
	public static void add(ItemTemplate it)
	{
		ItemTemplates.itemTemplates.put(it.id, it);
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x00005ADF File Offset: 0x00003CDF
	public static ItemTemplate get(short id)
	{
		return (ItemTemplate)ItemTemplates.itemTemplates.get(id);
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x00005AF6 File Offset: 0x00003CF6
	public static short getPart(short itemTemplateID)
	{
		return ItemTemplates.get(itemTemplateID).part;
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x00005B03 File Offset: 0x00003D03
	public static short getIcon(short itemTemplateID)
	{
		return ItemTemplates.get(itemTemplateID).iconID;
	}

	// Token: 0x04000646 RID: 1606
	public static MyHashTable itemTemplates = new MyHashTable();
}
