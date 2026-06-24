using Cortex.Studio.Global.Classes.Base;
using Cortex.Studio.Global.Interfaces.CodeGeneration;
using Cortex.Studio.Global.Interfaces.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.BusinessObjects.Classes.CodeGeneration
{
    [Table("CS_PROJ_DESENV_LING")]
    public partial class ProjetoDesenvolvimentoLinguagem : CxBaseEntity
    {
        #region Private Properties

        private int _id;
        private int _idProjetoDesenvolvimento;
        private int _idLinguagem;
        private string _descricao;

        #endregion

        #region Public Properties

        [Key]
        [Column("ID")]
        public int Id
        {
            get => _id;
            set => SetValue(ref _id, value);
        }

        [Column("IDPROJDESENV")]
        public int IDProjetoDesenvolvimento
        {
            get => _idProjetoDesenvolvimento;
            set => SetValue(ref _idProjetoDesenvolvimento, value);
        }

        [Column("IDLING")]
        public int IDLinguagem
        {
            get => _idLinguagem;
            set => SetValue(ref _idLinguagem, value);
        }

        [Column("DESCR")]
        public string Descricao
        {
            get => _descricao;
            set => SetValue(ref _descricao, value);
        }

        #endregion

        #region Parent Properties

        

        #endregion
    }
}
