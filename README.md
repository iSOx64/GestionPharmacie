# GestionPharmacie – WinForms (.NET 8)

Application de gestion d’officine : commandes, ventes, factures, stocks, alertes (stock/péremption), fournisseurs, clients et tableau de bord.

## Démarrage
- Prérequis : SQL Server LocalDB ou SQL Express ; .NET SDK 8+.
- Connexion : définie dans `Database.cs` (`.\SQLEXPRESS;Initial Catalog=GestionPharmacie;Integrated Security=True;TrustServerCertificate=True`). Adapter si besoin.
- Build/Run : ouvrir `WinFormsApp1.sln`, fermer toute instance en cours (sinon l’exécutable est verrouillé), puis `dotnet build` / lancer depuis Visual Studio.

## Architecture et réactions globales
- **Database.cs** : helpers `Query/Execute/Scalar`; création des tables fournisseurs ; client “comptoir” auto-créé pour ventes rapides.
- **AlertService.cs** : recalcul complet des alertes (types autorisés : `Stock faible`, `Péremption dépassée`, `Péremption proche`). Crée les alertes manquantes et clôture celles qui ne sont plus valides pour refléter l’état réel du stock/péremption.
- **AppEvents.cs** : bus d’événements léger pour signaler les changements (ventes, suppressions, mises à jour) et rafraîchir le dashboard immédiatement.
- **HistoryLogger.cs** : journalise chaque action CRUD et l’affiche sur le dashboard.

## Fonctionnalités par écran
- **Dashboard** (`Dashboard.cs`)
  - Compteurs : médicaments, clients actifs, commandes du mois, ventes payées du mois (dernière facture par commande, non annulée), factures impayées, alertes actives.
  - Tableaux : alertes actives, factures impayées, historique des actions.
  - Graphiques : ventes payées sur les 6 derniers mois ; répartition des stocks par catégorie.
  - Réagit aux `AppEvents.DataChanged` et relance `AlertService.SyncMedicamentsAlerts()` au chargement.

- **Médicaments** (`Medicament.cs`, `AddEditMedicamentDialog.cs`)
  - CRUD avec recherche référence/nom, seuils, péremption, fournisseurs liés.
  - Suppression : supprime d’abord les alertes liées, puis le médicament (transaction), rafraîchit stats et dashboard via `AppEvents`.
  - Ajout/modif : recalcul des alertes et notification dashboard.

- **Fournisseurs** (`Fournisseurs.cs`)
  - Gestion fournisseurs et liaisons médicaments (`FournisseurMedicaments`), filtre sur actifs.

- **Clients** (`Clients.cs`, `Inscription.cs`, `AuthService.cs`)
  - Gestion clients actifs ; auth de base ; client comptoir auto-créé pour les ventes sans fiche.

- **Commandes** (`Commandes.cs`, `NouvelleCommandeDialog.cs`)
  - Création commande : sélection client/comptoir, lignes (quantités contrôlées vs stock), décrément stock, génération facture associée, sync alertes, notification dashboard.
  - Changement statut (Livrée/Annulée) et paiement (Payé/Non payé).
  - **Bouton Supprimer commande** : supprime paiements → factures → détails → commande dans une transaction, puis rafraîchit la liste et le dashboard.

- **Factures** (`Factures.cs`)
  - Liste/filtre par statut/texte, export PDF.
  - **Bouton Supprimer facture** : supprime paiements liés puis facture (transaction), rafraîchit la liste et le dashboard.

- **Alertes** (table `Alertes`)
  - Conditions : stock ≤ seuil, péremption dépassée, péremption proche (≤30 jours).
  - Types contrôlés par contrainte CHECK (libellés exacts ci-dessus).
  - Dashboard affiche compteur et liste des alertes actives.

## Règles métier clés
- Ventes (dashboard) : somme des montants payés de la dernière facture par commande (statut facture = “Payé”, commande non “Annulée”) pour le mois courant.
- Suppressions :
  - Commande : paiements → factures → détails → commande (transaction).
  - Facture : paiements → facture (transaction).
  - Médicament : alertes liées → médicament (transaction).
- Alertes : libellés stricts pour respecter la contrainte CHECK en base.

## Points d’attention
- Fermer l’appli avant de builder (exécutable souvent verrouillé en Debug).
- Adapter la chaîne de connexion SQL à votre instance.
- Les types d’alertes doivent respecter la contrainte CHECK en base.
