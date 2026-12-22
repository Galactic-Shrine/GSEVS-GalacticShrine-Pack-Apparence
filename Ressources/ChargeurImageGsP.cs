#nullable enable
using GalacticShrine.Images;

namespace GalacticShrine.GsP.Apparence.Ressources {

	/**
	 * <summary>
	 *   [FR] Charge des images GsI depuis un paquet GsP.
	 *   [EN] Loads GsI images from a GsP package.
	 * </summary>
	 **/
	public static class ChargeurImageGsP {

		/**
		 * <summary>
		 *   [FR] Charge une image .GsI depuis un chemin interne d'un paquet .GsP.
		 *   [EN] Loads a .GsI image from an internal path in a .GsP package.
		 * </summary>
		 **/
		public static Image ChargerImage(string CheminPaquetGsP, string CheminInterne) {

			byte[] Donnees = ChargeurRessourceApparenceGsP.Charger(CheminPaquetGsP, CheminInterne);
			return ImageInterne.DepuisOctets(Donnees);
		}
	}
}
