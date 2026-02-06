using Hydra;
using System;
using System.Windows.Forms;

[assembly: CallbackAssemblyDescription("Sprawdzaj jednostke miary",
"Sprawdza czy jednostka miary to m3 i jeśli tak to wyświetla komunikat potwierdzający zmiane jm",
"Krzysztof Kurowski",
"1.0",
"8.0",
"06-02-2026")]

namespace HydraCheckUnitOnProduct
{
    [SubscribeProcedure((Procedures)Procedures.TwrEdycja, "callback na TWR")]
    public class HydraCallbackTwr : Callback
    {
        private ClaWindow Parent;
        private ClaWindow SaveButton;
        private decimal VolumeBefore;
        private decimal VolumeAfter;
        private string Unit;

        public override void Init()
        {
            AddSubscription(true, 0, Events.OpenWindow, new TakeEventDelegate(OnOpenWindow));
        }

        public bool OnOpenWindow(Procedures ProcId, int ControlId, Events Event)
        {
            Parent = GetWindow();
            VolumeBefore = TwrKarty.Twr_ObjetoscL / TwrKarty.Twr_ObjetoscM;
            SaveButton = Parent.AllChildren["?Cli_Zapisz"];
            SaveButton.OnBeforeAccepted += new TakeEventDelegate(CheckUnit);

            return true;
        }

        private bool CheckUnit(Procedures ProcId, int ControlId, Events Event)
        {
            try
            {
                Unit = TwrKarty.Twr_WymJm;
                VolumeAfter = TwrKarty.Twr_ObjetoscL / TwrKarty.Twr_ObjetoscM;
                if (VolumeAfter != VolumeBefore && Unit == "m")
                {
                    var volumeInCm3 = VolumeAfter * 1000000m;
                    string message = $"UWAGA ustawiono jednostkę miary metr sześcienny." +
                        $"{Environment.NewLine}Czy jesteś pewien że wprowadzone wymiary są w metrach?" +
                        $"{Environment.NewLine}{Environment.NewLine}" +
                        $"Aktualna ustawiona objętość: {VolumeAfter} m3" +
                        $"{Environment.NewLine}Objętość w przeliczeniu na cm3: {volumeInCm3} cm3";

                    Runtime.WindowController.UnlockThread();
                    DialogResult result = MessageBox.Show(message, "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    Runtime.WindowController.LockThread();
                    if (result == DialogResult.No)
                    {
                        Runtime.WindowController.PostEvent(SaveButton.Id, Events.Rejected);
                        base.Exit();
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Runtime.WindowController.UnlockThread();
                MessageBox.Show(ex.ToString());
                Runtime.WindowController.LockThread();
            }
            return true;
        }
        public override void Cleanup()
        {
        }
    }
}
