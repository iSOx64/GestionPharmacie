using System;

namespace GestionPharmacie
{
    // Petit bus d'événements pour signaler les changements de données (ventes, alertes, stocks)
    public static class AppEvents
    {
        public static event Action? DataChanged;

        public static void RaiseDataChanged() => DataChanged?.Invoke();
    }
}
