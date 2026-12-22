#nullable enable
using System;

using GalacticShrine.Exceptions.GsP;

using GsPArchive = GalacticShrine.GsP.GsP;

namespace GalacticShrine.GsP.Apparence.Ressources {

	/**
	 * <summary>
	 *   [FR] Charge des ressources brutes Apparence depuis un paquet GsP, sans dépendance graphique.
	 *   [EN] Loads raw Apparence resources from a GsP package, without graphical dependency.
	 * </summary>
	 **/
	public static class ChargeurRessourceApparenceGsP {

		public static byte[] Charger(string CheminPaquetGsP, string CheminInterne) {
			if(string.IsNullOrWhiteSpace(CheminPaquetGsP)) {
				throw new GspArgumentException("Le chemin du paquet GsP est vide.", nameof(CheminPaquetGsP));
			}

			if(string.IsNullOrWhiteSpace(CheminInterne)) {
				throw new GspArgumentException("Le chemin interne est vide.", nameof(CheminInterne));
			}

			using GsPArchive Paquet = new();
			Paquet.Ouvrir(CheminPaquetGsP);
			return Paquet.Lire(CheminInterne);
		}
	}
}
