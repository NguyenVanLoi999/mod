using System;

namespace Mod.AcMa
{
	// Token: 0x020000F5 RID: 245
	public class MainMod : IActionListener, IChatable
	{
		// Token: 0x06000AE5 RID: 2789
		public static MainMod getInstance()
		{
			if (MainMod._Instance == null)
			{
				MainMod._Instance = new MainMod();
			}
			return MainMod._Instance;
		}

		// Token: 0x06000AE6 RID: 2790
		public void perform(int idAction, object p)
		{
		}

		// Token: 0x06000AE7 RID: 2791
		public void onChatFromMe(string text, string to)
		{
			if (ChatTextField.gI().tfChat.getText() == null || ChatTextField.gI().tfChat.getText().Equals(string.Empty) || text.Equals(string.Empty) || text == null)
			{
				ChatTextField.gI().isShow = false;
				MainMod.ResetChatTextField();
				return;
			}
			if (MainMod.blockChat)
			{
				return;
			}
			int num;
			if (!string.IsNullOrEmpty(text) && text.Length >= 2 && text[0] == 's' && int.TryParse(text.Substring(1), out num) && text == "s" + num.ToString())
			{
				MainMod.sp = num;
				GameScr.info1.addInfo("Tốc độ chạy là " + num.ToString(), 0);
				ChatTextField.gI().tfChat.setText(string.Empty);
				return;
			}
			if (text.Length >= 2 && text[0] == 'k' && int.TryParse(text.Substring(1), out num) && text == "k" + num.ToString())
			{
				Service.gI().requestChangeZone(num, -1);
				GameScr.info1.addInfo("Đang đổi sang khu " + num.ToString(), 0);
				return;
			}
		}

		// Token: 0x06000AE8 RID: 2792
		public void onCancelChat()
		{
		}

		// Token: 0x06000AEB RID: 2795
		public static void ResetChatTextField()
		{
			ChatTextField.gI().strChat = "Chat";
			ChatTextField.gI().tfChat.name = "chat";
			ChatTextField.gI().isShow = false;
		}

		// Token: 0x06000AEC RID: 2796
		public static void Update()
		{
			if (global::Char.myCharz() != null)
			{
				global::Char.myCharz().cspeed = MainMod.sp;
			}
		}

		// Token: 0x0400158E RID: 5518
		public static MainMod _Instance;

		// Token: 0x0400158F RID: 5519
		public static int sp = 8;

		// Token: 0x040017CC RID: 6092
		public static bool blockChat = true;
	}
}
