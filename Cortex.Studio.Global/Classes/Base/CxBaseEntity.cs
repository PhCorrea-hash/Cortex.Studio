using Cortex.Studio.Global.Classes.Data.Classes;
using Cortex.Studio.Global.Classes.Session;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Classes.Base
{
    public abstract class CxBaseEntity
    {
        // Campos de Auditoria
        [NotMapped]
        public Guid Id { get; protected set; }

        [Column("dthoracad")]
        public DateTime CreatedAt { get; protected set; }

        [Column("dthoraalt")]
        public DateTime? UpdatedAt { get; protected set; }

        [NotMapped]
        public bool IsDeleted { get; protected set; }

        [Column("idusucad")]
        public Guid CreatedByUserId { get; protected set; }

        [NotMapped]
        public Guid? DomainContextId { get; protected set; }

        // Rastreamento de Estado
        [NotMapped]
        public bool IsDirty { get; private set; }

        [NotMapped]
        public bool IsLoadedFromDatabase { get; private set; } = false;

        #region Hooks

        /// <summary>
        /// Executado antes de inserir no banco. Retorne false para cancelar a operação.
        /// </summary>
        protected virtual Task<bool> OnBeforeInsertAsync() => Task.FromResult(true);

        /// <summary>
        /// Executado logo após o INSERT ter sucesso no banco.
        /// </summary>
        protected virtual Task OnAfterInsertAsync() => Task.CompletedTask;

        /// <summary>
        /// Executado antes de atualizar. Retorne false para cancelar a operação.
        /// </summary>
        protected virtual Task<bool> OnBeforeUpdateAsync() => Task.FromResult(true);

        /// <summary>
        /// Executado logo após o UPDATE ter sucesso no banco.
        /// </summary>
        protected virtual Task OnAfterUpdateAsync() => Task.CompletedTask;

        /// <summary>
        /// Executado antes de deletar (soft delete). Retorne false para cancelar a operação.
        /// </summary>
        protected virtual Task<bool> OnBeforeDeleteAsync() => Task.FromResult(true);

        /// <summary>
        /// Executado logo após o DELETE ter sucesso no banco.
        /// </summary>
        protected virtual Task OnAfterDeleteAsync() => Task.CompletedTask;

        #endregion

        protected CxBaseEntity()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            IsDeleted = false;
            IsDirty = true;
            CreatedByUserId = CxSession.CurrentUserId;
            DomainContextId = CxSession.CurrentDomainId;
        }

        // Método chamado após salvar no banco ou ao carregar dados do banco
        public void AcceptChanges()
        {
            IsDirty = false;
            UpdatedAt = DateTime.Now;
        }

        // Método explícito, caso precise forçar a atualização
        public void MarkDirty()
        {
            IsDirty = true;       
        }

        public void MarkLoadedFromDatabase()
        {
            IsLoadedFromDatabase = true;
            IsDirty = false; 
        }

        /// <summary>
        /// O Handler central para todas as propriedades.
        /// </summary>
        /// <typeparam name="T">O tipo da propriedade</typeparam>
        /// <param name="backingField">Referência para o campo privado</param>
        /// <param name="value">O novo valor</param>
        /// <param name="propertyName">O nome da propriedade (injetado automaticamente pelo C#)</param>
        /// <returns>True se o valor foi alterado, False se era igual.</returns>
        protected bool SetValue<T>(ref T backingField, T value, [CallerMemberName] string propertyName = "")
        {
            // Compara o valor atual com o novo valor
            if (EqualityComparer<T>.Default.Equals(backingField, value))
            {
                return false; // Não mudou nada
            }

            // Atualiza o campo privado
            backingField = value;

            // Dispara as lógicas de alteração
            MarkDirty();

            // Você pode até criar um log aqui se quiser rastrear o que mudou no terminal
            // CxLogger.Log("EntityTracker", $"Propriedade {propertyName} alterada no modelo {this.GetType().Name}");

            return true;
        }

        /// <summary>
        /// Executa um comando SQL (Insert, Update, Delete) sem vazar a conexão.
        /// </summary>
        protected async Task<int> ExecuteSqlAsync(string sql, object parameters = null)
        {
            // A conexão nasce e morre exclusivamente dentro destas chaves
            using var conn = await CxDatabase.CreateOpenConnectionAsync().ConfigureAwait(false);
            return await conn.ExecuteAsync(sql, parameters);
        }

        /// <summary>
        /// Busca dados e retorna uma lista de entidades ou dinâmicos.
        /// </summary>
        protected async Task<IEnumerable<TResult>> QuerySqlAsync<TResult>(string sql, object parameters = null)
        {
            using var conn = await CxDatabase.CreateOpenConnectionAsync().ConfigureAwait(false);
            return await conn.QueryAsync<TResult>(sql, parameters);
        }

        protected static async Task<IEnumerable<TResult>> QuerySqlStaticAsync<TResult>(string sql, object parameters = null)
        {
            using var conn = await CxDatabase.CreateOpenConnectionAsync().ConfigureAwait(false);
            return await conn.QueryAsync<TResult>(sql, parameters);
        }
    }
}
