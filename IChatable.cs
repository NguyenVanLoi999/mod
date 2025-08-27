using System;

// Token: 0x020000AB RID: 171
public interface IChatable
{
	// Token: 0x060007C8 RID: 1992
	void onChatFromMe(string text, string to);

	// Token: 0x060007C9 RID: 1993
	void onCancelChat();
}
