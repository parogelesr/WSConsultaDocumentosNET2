using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibUtileriasCO.Entidades.Propiedades
{
    // RRPC|20-04-2021|PC-1287|Se comenta para ser reemplazado por TipoNotaNominaIndividualDeAjuste.
    ///// <summary>
    ///// Representa la opción de nómina individual de ajuste.
    ///// </summary>
    //public enum OpcionNominaIndividualDeAjuste
    //{
    //    Reemplazar,
    //    Eliminar
    //}

    /*!
     * \brief Representa la opción de nómina individual de ajuste.
     * \date 20/04/2021
     */
    /// <summary>
    /// Representa la opción de nómina individual de ajuste.
    /// </summary>
    public struct TipoNotaNominaIndividualDeAjuste // RRPC|20-04-2021|PC-1287|Se cambia tipo y nombre.
    {
        /*!
         * \brief Opción Reemplazar. Cuando se trate de un reemplazo de nómina.
         */
        /// <summary>
        /// Opción Reemplazar. Cuando se trate de un reemplazo de nómina.
        /// </summary>
        public const string Reemplazar = "1"; // RRPC|20-04-2021|PC-1287|Se cambia tipo.

        /*!
         * \brief Opción Eliminar. Cuando se trate de eliminar una nómina.
         */
        /// <summary>
        /// Opción Eliminar. Cuando se trate de eliminar una nómina.
        /// </summary>
        public const string Eliminar = "2"; // RRPC|20-04-2021|PC-1287|Se cambia tipo.
    }
}
