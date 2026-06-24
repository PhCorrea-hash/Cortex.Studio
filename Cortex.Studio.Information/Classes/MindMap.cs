using Cortex.Studio.Global.Classes.Base;
using Cortex.Studio.Global.Classes.Session;
using Cortex.Studio.Global.Interfaces.Information;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Information.Classes
{
    public partial class MindMap : CxBaseEntity, IMindMap
    {
        private string _title = string.Empty;
        private string _contentData = "{}";

        public string Title
        {
            get => _title;
            set => SetValue(ref _title, value);
        }

        public string ContentData
        {
            get => _contentData;
            set => SetValue(ref _contentData, value);
        }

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

        /// <summary>
        /// Retorna um MindMap específico pelo ID, garantindo que ele pertença ao contexto atual.
        /// </summary>
        public static async Task<MindMap?> GetByIdAsync(Guid id)
        {
            string sql;
            object parameters;

            // Filtro dinâmico para garantir que o usuário não acesse um mapa de outra empresa/contexto
            if (CxSession.IsDomainContext)
            {
                sql = "SELECT * FROM mind_maps WHERE id = @Id AND domain_context_id = @DomainId AND is_deleted = false LIMIT 1";
                parameters = new { Id = id, DomainId = CxSession.CurrentDomainId };
            }
            else
            {
                sql = "SELECT * FROM mind_maps WHERE id = @Id AND domain_context_id IS NULL AND created_by_user_id = @UserId AND is_deleted = false LIMIT 1";
                parameters = new { Id = id, UserId = CxSession.CurrentUserId };
            }

            var result = await QuerySqlStaticAsync<MindMap>(sql, parameters);
            var map = result.FirstOrDefault();

            if (map != null)
            {
                map.MarkLoadedFromDatabase();
            }

            return map;
        }

        /// <summary>
        /// Retorna todos os MindMaps disponíveis para a sessão atual.
        /// </summary>
        public static async Task<IEnumerable<MindMap>> GetAllAsync()
        {
            string sql;
            object parameters;

            if (CxSession.IsDomainContext)
            {
                sql = "SELECT * FROM mind_maps WHERE domain_context_id = @DomainId AND is_deleted = false ORDER BY created_at DESC";
                parameters = new { DomainId = CxSession.CurrentDomainId };
            }
            else
            {
                sql = "SELECT * FROM mind_maps WHERE domain_context_id IS NULL AND created_by_user_id = @UserId AND is_deleted = false ORDER BY created_at DESC";
                parameters = new { UserId = CxSession.CurrentUserId };
            }

            var results = await QuerySqlStaticAsync<MindMap>(sql, parameters);

            // Reseta o estado "sujo" de todos os objetos carregados
            foreach (var map in results)
            {
                map.AcceptChanges();
            }

            return results;
        }

        public async Task<bool> InsertAsync()
        {
            if (!await OnBeforeInsertAsync())
                return false;

            string sql = @"
                INSERT INTO mind_maps (
                    id, 
                    title, 
                    content_data, 
                    created_at, 
                    updated_at, 
                    is_deleted, 
                    created_by_user_id, 
                    domain_context_id
                ) VALUES (
                    @Id, 
                    @Title, 
                    @ContentData, 
                    @CreatedAt, 
                    @UpdatedAt, 
                    @IsDeleted, 
                    @CreatedByUserId, 
                    @DomainContextId
                );";

            try
            {
                int rowsAffected = await ExecuteSqlAsync(sql, this);

                if (rowsAffected > 0)
                {
                    this.AcceptChanges();
                    await OnAfterInsertAsync();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync()
        {            
            if (!this.IsDirty) return true;

            if (!await OnBeforeUpdateAsync())
                return false;

            string sql = @"
                UPDATE mind_maps 
                SET title = @Title, 
                    content_data = @ContentData, 
                    updated_at = @UpdatedAt
                WHERE id = @Id;";

            try
            {
                int rowsAffected = await ExecuteSqlAsync(sql, this);

                if (rowsAffected > 0)
                {
                    this.AcceptChanges();
                    await OnAfterUpdateAsync();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> SaveAsync()
        {
            if (!this.IsDirty) return true; 

            string sql = @"
                INSERT INTO mind_maps (id, title, content_data)
                VALUES (@Id, @Title, @ContentData)
                ON CONFLICT (id) DO UPDATE 
                SET title = @Title, content_data = @ContentData;";

            await ExecuteSqlAsync(sql, this);

            this.AcceptChanges();
            return true;
        }

        public async Task<bool> DeleteAsync()
        {
            if (!await OnBeforeDeleteAsync())
                return false;

            string sql = "UPDATE mind_maps SET is_deleted = true WHERE id = @Id";
            await ExecuteSqlAsync(sql, new { Id = this.Id });
            await OnAfterDeleteAsync();
            return true;
        }
    }
}
