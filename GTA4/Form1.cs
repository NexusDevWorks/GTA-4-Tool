using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using XDevkit;

namespace GTA4
{
    public partial class Form1 : XtraForm
    {
        private IXboxConsole jtag;

        public Form1()
        {
            InitializeComponent();
        }

        private bool EnsureConnected()
        {
            if (jtag == null)
            {
                XtraMessageBox.Show("Not connected. Click Connect first.", "GTA4 Tool");
                return false;
            }

            return true;
        }

        private void conButton_Click(object sender, EventArgs e)
        {
            if (jtag.Connect(out jtag))
            {
                jtag.XNotify("Connected to GTA4 Tool!\nCredits to 'OhItsDiiTz'", 14U);
            }
            else
            {
                XtraMessageBox.Show("Failed To Connect");
            }
        }

        private void addMoneyBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.AddMoney1000();
        }

        private void takeMoneyButton_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.SubtractMoney1000();
        }

        private void addCustomValue_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;

            if (!int.TryParse(moneyValueText.Text, out int value))
            {
                XtraMessageBox.Show("Enter a valid whole number amount.", "Invalid Value");
                return;
            }

            jtag.ModifyMoney(value);
        }

        private void removeCustomValue_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;

            if (!int.TryParse(moneyValueText.Text, out int value))
            {
                XtraMessageBox.Show("Enter a valid whole number amount.", "Invalid Value");
                return;
            }

            jtag.ModifyMoney(-value);
        }

        private void fullHealthBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.RefillHealth();
        }

        private void fullArmourBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.RefillArmour();
        }

        private void removeWantedBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.RemoveWanted();
        }

        private void nevaTiredBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.ToggleNeverTired();
        }

        private void fastReloadBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.ToggleFastReload();
        }

        private void driveByBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.ToggleDriveBy();
        }

        private void healthCareBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.ToggleFreeHealthCare();
        }

        private void fireProofBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.ToggleFireProof();
        }

        private void gangHassleBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.ToggleGangsCanHassle();
        }

        private void playerControlBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.TogglePlayerControl();
        }

        private void teleVehiclesBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;

            jtag.TeleportVehiclesToPlayer();
            jtag.TeleportVehiclesToPlayer(0, 10.0f);
        }

        private void saveLocBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.SavePlayerLocation();
        }

        private void loadLocBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.LoadPlayerLocation();
        }

        private void telePedBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            jtag.TeleportPedsToPlayer();
        }

        private void godModeBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;

            bool godmodeOn = jtag.ToggleGodmode();
            XtraMessageBox.Show(godmodeOn ? "Godmode ON!" : "Godmode OFF!", "Success!");
        }

        private void weaponsOnDeathBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;

            bool keepWeapons = jtag.ToggleKeepWeaponsOnDeath();
            XtraMessageBox.Show(keepWeapons ? "Weapons are kept!" : "Weapons are not kept!", "Success!");
        }

        private void togJumpBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;

            bool canJump = jtag.ToggleJump();
            XtraMessageBox.Show(canJump ? "You can jump again!" : "You can no longer jump!", "Success!");
        }

        private void togCrouchBtn_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;

            bool canCrouch = jtag.ToggleCrouch();
            XtraMessageBox.Show(canCrouch ? "You can crouch now!" : "You can no longer crouch!", "Success!");
        }
    }

    public static class CFunctions
    {
        public static uint GetPlayer(this IXboxConsole console, int idx)
        {
            return (uint)console.ReadInt32(0x82C01C70u + (uint)(idx * 4));
        }

        public static uint GetLocalPlayerPed(this IXboxConsole console)
        {
            uint player = console.GetPlayer(0);
            if (player == 0)
                return 0;

            return (uint)console.ReadInt32(player + 0x578);
        }

        public static uint GetAudWeaponAudioEntity(this IXboxConsole console, uint m_unk)
        {
            uint weaponIdentifier = (uint)console.ReadInt32(m_unk + 0x14);

            if (weaponIdentifier == 0)
            {
                int unkValue = console.ReadInt32(m_unk);

                if (unkValue == 0 || unkValue == 10)
                    return (uint)console.ReadInt32(m_unk + 0x20);

                return 0;
            }

            uint result = (uint)console.ReadInt32(weaponIdentifier + 0x258);
            if (result == 0)
                return 0;

            int left = console.ReadInt32(result + 0x14);
            int index = console.ReadInt32(m_unk);
            uint rightAddr = (uint)(8 * index) + m_unk + 0x24;
            int right = console.ReadInt32(rightAddr);

            if (left != right)
                return 0;

            return result;
        }
    }

    public static class Cheats
    {
        private const uint MoneyOffset = 0x4A0;
        private const uint HealthOffset = 0x1E4;
        private const uint ArmourOffset = 0x9D8;

        private const uint WantedOffset = 0xC8;
        private const uint PlayerControlOffset = 0x4B0;

        private const uint NeverTiredOffset = 0x53A;
        private const uint FastReloadOffset = 0x53B;
        private const uint FireProofOffset = 0x53C;

        private const uint FreeHealthCareOffset = 0x543;
        private const uint DriveByOffset = 0x544;
        private const uint GangsCanHassleOffset = 0x545;

        private const uint PedFlagsOffset = 0x118;
        private const int GodmodeFlag = 0x200000;

        private const uint PedFlagsOffset2 = 0x230;
        private const int KeepWeaponsFlag = 0x40000;

        public static void ModifyMoney(this IXboxConsole console, int amount)
        {
            uint playerPtr = console.GetPlayer(0);
            if (playerPtr == 0)
                return;

            uint moneyAddress = playerPtr + MoneyOffset;

            int currentMoney = console.ReadInt32(moneyAddress);
            console.WriteInt32(moneyAddress, currentMoney + amount);
        }

        public static void AddMoney1000(this IXboxConsole console) => console.ModifyMoney(100000);
        public static void SubtractMoney1000(this IXboxConsole console) => console.ModifyMoney(-100000);

        public static void RefillHealth(this IXboxConsole console, float value = 200.0f)
        {
            uint pedPtr = console.GetLocalPlayerPed();
            if (pedPtr == 0) return;

            console.WriteFloat(pedPtr + HealthOffset, value);
        }

        public static void RefillArmour(this IXboxConsole console, float value = 100.0f)
        {
            uint pedPtr = console.GetLocalPlayerPed();
            if (pedPtr == 0) return;

            console.WriteFloat(pedPtr + ArmourOffset, value);
        }

        public static void RemoveWanted(this IXboxConsole console)
        {
            uint player = console.GetPlayer(0);
            if (player == 0) return;

            console.WriteInt32(player + WantedOffset, 0);
        }

        public static void TogglePlayerControl(this IXboxConsole console)
        {
            uint player = console.GetPlayer(0);
            if (player == 0) return;

            int control = console.ReadInt32(player + PlayerControlOffset);
            console.WriteInt32(player + PlayerControlOffset, control == 32 ? 0 : 32);
        }

        private static void ToggleByteFlag(this IXboxConsole console, uint basePtr, uint offset)
        {
            byte current = console.ReadByte(basePtr + offset);
            console.WriteByte(basePtr + offset, (byte)(current == 1 ? 0 : 1));
        }

        public static void ToggleNeverTired(this IXboxConsole console)
        {
            uint player = console.GetPlayer(0);
            if (player == 0) return;

            console.ToggleByteFlag(player, NeverTiredOffset);
        }

        public static void ToggleFastReload(this IXboxConsole console)
        {
            uint player = console.GetPlayer(0);
            if (player == 0) return;

            console.ToggleByteFlag(player, FastReloadOffset);
        }

        public static void ToggleFireProof(this IXboxConsole console)
        {
            uint player = console.GetPlayer(0);
            if (player == 0) return;

            console.ToggleByteFlag(player, FireProofOffset);
        }

        public static void ToggleFreeHealthCare(this IXboxConsole console)
        {
            uint player = console.GetPlayer(0);
            if (player == 0) return;

            console.ToggleByteFlag(player, FreeHealthCareOffset);
        }

        public static void ToggleDriveBy(this IXboxConsole console)
        {
            uint player = console.GetPlayer(0);
            if (player == 0) return;

            console.ToggleByteFlag(player, DriveByOffset);
        }

        public static void ToggleGangsCanHassle(this IXboxConsole console)
        {
            uint player = console.GetPlayer(0);
            if (player == 0) return;

            console.ToggleByteFlag(player, GangsCanHassleOffset);
        }

        public static void SavePlayerLocation(this IXboxConsole console)
        {
            uint ped = console.GetLocalPlayerPed();
            if (ped == 0) return;

            uint phConstrainedCollider = (uint)console.ReadInt32(ped + 0x6FC);
            if (phConstrainedCollider == 0) return;

            TeleportState.SavedLocation[0] = console.ReadFloat(phConstrainedCollider + 0x100);
            TeleportState.SavedLocation[1] = console.ReadFloat(phConstrainedCollider + 0x104);
            TeleportState.SavedLocation[2] = console.ReadFloat(phConstrainedCollider + 0x108);
        }

        public static void LoadPlayerLocation(this IXboxConsole console)
        {
            uint ped = console.GetLocalPlayerPed();
            if (ped == 0) return;

            uint phConstrainedCollider = (uint)console.ReadInt32(ped + 0x6FC);
            if (phConstrainedCollider == 0) return;

            console.WriteFloat(phConstrainedCollider + 0x100, TeleportState.SavedLocation[0]);
            console.WriteFloat(phConstrainedCollider + 0x104, TeleportState.SavedLocation[1]);
            console.WriteFloat(phConstrainedCollider + 0x108, TeleportState.SavedLocation[2]);
        }

        public static bool ToggleKeepWeaponsOnDeath(this IXboxConsole console)
        {
            uint ped = console.GetLocalPlayerPed();
            if (ped == 0)
                return false;

            int flags = console.ReadInt32(ped + PedFlagsOffset2);
            bool enabled = (flags & KeepWeaponsFlag) != 0;

            console.WriteInt32(
                ped + PedFlagsOffset2,
                enabled ? (flags & ~KeepWeaponsFlag) : (flags | KeepWeaponsFlag)
            );

            return !enabled;
        }

        public static bool ToggleGodmode(this IXboxConsole console)
        {
            uint ped = console.GetLocalPlayerPed();
            if (ped == 0)
                return false;

            int flags = console.ReadInt32(ped + PedFlagsOffset);
            bool enabled = (flags & GodmodeFlag) != 0;

            console.WriteInt32(
                ped + PedFlagsOffset,
                enabled ? (flags & ~GodmodeFlag) : (flags | GodmodeFlag)
            );

            return !enabled;
        }

        public static class TeleportState
        {
            public static float[] SavedLocation = new float[3];
        }
    }

    public static class VehicleCheats
    {
        private const uint VehiclePoolPtr = 0x82FB0700u;

        private const uint PhConstrainedColliderOffset = 0x1524;

        private const uint ColPosX = 0x100;
        private const uint ColPosY = 0x104;
        private const uint ColPosZ = 0x108;

        private const uint PlayerPosX = 0xA0;
        private const uint PlayerPosY = 0xA4;
        private const uint PlayerPosZ = 0xA8;

        public static void TeleportVehiclesToPlayer(this IXboxConsole console, int playerIndex = 0, float zOffset = 5.0f)
        {
            uint vehiclePool = (uint)console.ReadInt32(VehiclePoolPtr);
            if (vehiclePool == 0) return;

            uint list = (uint)console.ReadInt32(vehiclePool);
            if (list == 0) return;

            int listCount = console.ReadInt32(vehiclePool + 0x8);
            if (listCount <= 0) return;

            uint vehicleSize = (uint)console.ReadInt32(vehiclePool + 0xC);
            if (vehicleSize == 0) return;

            uint player = console.GetPlayer(playerIndex);
            if (player == 0) return;

            float px = console.ReadFloat(player + PlayerPosX);
            float py = console.ReadFloat(player + PlayerPosY);
            float pz = console.ReadFloat(player + PlayerPosZ) + zOffset;

            for (int i = 0; i < listCount; i++)
            {
                uint vehicle = list + (vehicleSize * (uint)i);

                uint phConstrainedCollider = (uint)console.ReadInt32(vehicle + PhConstrainedColliderOffset);
                if (phConstrainedCollider == 0)
                    continue;

                console.WriteFloat(phConstrainedCollider + ColPosX, px);
                console.WriteFloat(phConstrainedCollider + ColPosY, py);
                console.WriteFloat(phConstrainedCollider + ColPosZ, pz);
            }
        }
    }

    public static class PedCheats
    {
        private const uint PedPoolPtr = 0x831D5388u;

        private const uint PhConstrainedColliderOffset = 0x6FC;

        private const uint ColPosX = 0x100;
        private const uint ColPosY = 0x104;
        private const uint ColPosZ = 0x108;

        private const uint PlayerPosX = 0xA0;
        private const uint PlayerPosY = 0xA4;
        private const uint PlayerPosZ = 0xA8;

        public static void TeleportPedsToPlayer(this IXboxConsole console, int playerIndex = 0, float zOffset = 5.0f)
        {
            uint pedPool = (uint)console.ReadInt32(PedPoolPtr);
            if (pedPool == 0) return;

            uint list = (uint)console.ReadInt32(pedPool);
            if (list == 0) return;

            int listCount = console.ReadInt32(pedPool + 0x8);
            if (listCount <= 0) return;

            uint pedSize = (uint)console.ReadInt32(pedPool + 0xC);
            if (pedSize == 0) return;

            uint player = console.GetPlayer(playerIndex);
            if (player == 0) return;

            uint localPed = console.GetLocalPlayerPed();
            if (localPed == 0) return;

            float px = console.ReadFloat(player + PlayerPosX);
            float py = console.ReadFloat(player + PlayerPosY);
            float pz = console.ReadFloat(player + PlayerPosZ) + zOffset;

            for (int i = 0; i < listCount; i++)
            {
                uint ped = list + (pedSize * (uint)i);
                uint phConstrainedCollider = (uint)console.ReadInt32(ped + PhConstrainedColliderOffset);

                if (phConstrainedCollider == 0 || ped == localPed)
                    continue;

                console.WriteFloat(phConstrainedCollider + ColPosX, px);
                console.WriteFloat(phConstrainedCollider + ColPosY, py);
                console.WriteFloat(phConstrainedCollider + ColPosZ, pz);
            }
        }
    }

    public static class MovementCheats
    {
        private const uint MovementFlagsOffset = 0x244;

        private const int DisableJumpFlag = 0x08000000;
        private const int DisableCrouchFlag = 0x04000000;

        public static bool ToggleJump(this IXboxConsole console)
        {
            uint ped = console.GetLocalPlayerPed();
            if (ped == 0)
                return false;

            int flags = console.ReadInt32(ped + MovementFlagsOffset);
            bool disabled = (flags & DisableJumpFlag) != 0;

            console.WriteInt32(
                ped + MovementFlagsOffset,
                disabled ? (flags & ~DisableJumpFlag) : (flags | DisableJumpFlag)
            );

            return disabled; 
        }

        public static bool ToggleCrouch(this IXboxConsole console)
        {
            uint ped = console.GetLocalPlayerPed();
            if (ped == 0)
                return false;

            int flags = console.ReadInt32(ped + MovementFlagsOffset);
            bool disabled = (flags & DisableCrouchFlag) != 0;

            console.WriteInt32(
                ped + MovementFlagsOffset,
                disabled ? (flags & ~DisableCrouchFlag) : (flags | DisableCrouchFlag)
            );

            return disabled;
        }
    }
}
