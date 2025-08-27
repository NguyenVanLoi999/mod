using System;

// Token: 0x020000AC RID: 172
public interface IMapObject
{
	// Token: 0x060007CA RID: 1994
	int getX();

	// Token: 0x060007CB RID: 1995
	int getY();

	// Token: 0x060007CC RID: 1996
	int getW();

	// Token: 0x060007CD RID: 1997
	int getH();

	// Token: 0x060007CE RID: 1998
	void stopMoving();

	// Token: 0x060007CF RID: 1999
	bool isInvisible();
}
