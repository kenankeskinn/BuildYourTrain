using BuildYourTrain.Core;

namespace BuildYourTrain.UI
{
    public static class ContentIcons
    {
        public static string GetClass(BranchContent content)
        {
            switch (content)
            {
                case BranchContent.Coal: return "icon-coal";
                case BranchContent.Iron: return "icon-iron";
                case BranchContent.CommonCrate: return "icon-crate-common";
                case BranchContent.ValuableCrate: return "icon-crate-valuable";
                case BranchContent.RareCrate: return "icon-crate-rare";
                case BranchContent.Turbo: return "icon-turbo";
                case BranchContent.Magnet: return "icon-magnet";
                case BranchContent.Shield: return "icon-shield";
                case BranchContent.CargoGuard: return "icon-cargo-guard";
                case BranchContent.Rewind: return "icon-rewind";
                default: return "icon-crash";
            }
        }
    }
}
