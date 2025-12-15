using System;
using System.Collections.Generic;
using System.Data.OleDb;
using пр_21.Model;
using пр_21.Interfaces;
using пр_21.Classes.Common;

namespace пр_21.Classes
{
    public class DocumentContext : Document, IDocument
    {
        public List<DocumentContext> AllDocuments()
        {
            List<DocumentContext> allDocuments = new List<DocumentContext>();
            OleDbConnection connection = DBConnection.Connection();

            try
            {
                OleDbDataReader dataDocuments = DBConnection.Query("SELECT * FROM [Документы]", connection);
                while (dataDocuments.Read())
                {
                    DocumentContext newDocument = new DocumentContext();
                    newDocument.id = dataDocuments.GetInt32(0);
                    newDocument.src = dataDocuments.IsDBNull(1) ? "" : dataDocuments.GetString(1);
                    newDocument.name = dataDocuments.IsDBNull(2) ? "" : dataDocuments.GetString(2);
                    newDocument.user = dataDocuments.IsDBNull(3) ? "" : dataDocuments.GetString(3);
                    newDocument.id_document = dataDocuments.GetInt32(4);
                    newDocument.date = dataDocuments.IsDBNull(5) ? DateTime.MinValue : dataDocuments.GetDateTime(5);
                    newDocument.status = dataDocuments.GetInt32(6);
                    newDocument.vector = dataDocuments.IsDBNull(7) ? "" : dataDocuments.GetString(7);
                    allDocuments.Add(newDocument);
                }
                dataDocuments.Close();
            }
            finally
            {
                DBConnection.CloseConnection(connection);
            }

            return allDocuments;
        }

        public void Save(bool Update = false)
        {
            if (Update)
            {
                UpdateDocument();
            }
            else
            {
                InsertDocument();
            }
        }

        private void UpdateDocument()
        {
            OleDbConnection connection = DBConnection.Connection();

            try
            {
                string sql = @"
                    UPDATE [Документы] 
                    SET 
                        [Изображение] = @src,
                        [Наименование] = @name,
                        [Ответственный] = @user,
                        [Код документа] = @id_doc,
                        [Дата поступления] = @date,
                        [Статус] = @status,
                        [Направление] = @vector
                    WHERE [Код] = @id";

                using (OleDbCommand cmd = new OleDbCommand(sql, connection))
                {
                    // Добавляем параметры в ТОЧНОМ порядке как в SQL
                    cmd.Parameters.Add("@src", OleDbType.VarWChar).Value = this.src ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@name", OleDbType.VarWChar).Value = this.name ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@user", OleDbType.VarWChar).Value = this.user ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@id_doc", OleDbType.Integer).Value = this.id_document;
                    cmd.Parameters.Add("@date", OleDbType.DBDate).Value = this.date;
                    cmd.Parameters.Add("@status", OleDbType.Integer).Value = this.status;
                    cmd.Parameters.Add("@vector", OleDbType.VarWChar).Value = this.vector ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@id", OleDbType.Integer).Value = this.id;

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении документа: {ex.Message}");
            }
            finally
            {
                DBConnection.CloseConnection(connection);
            }
        }

        private void InsertDocument()
        {
            OleDbConnection connection = DBConnection.Connection();

            try
            {
                string sql = @"
                    INSERT INTO [Документы] 
                        ([Изображение], 
                         [Наименование], 
                         [Ответственный], 
                         [Код документа], 
                         [Дата поступления], 
                         [Статус], 
                         [Направление]) 
                    VALUES 
                        (@src, @name, @user, @id_doc, @date, @status, @vector)";

                using (OleDbCommand cmd = new OleDbCommand(sql, connection))
                {
                    cmd.Parameters.Add("@src", OleDbType.VarWChar).Value = this.src ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@name", OleDbType.VarWChar).Value = this.name ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@user", OleDbType.VarWChar).Value = this.user ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@id_doc", OleDbType.Integer).Value = this.id_document;
                    cmd.Parameters.Add("@date", OleDbType.DBDate).Value = this.date;
                    cmd.Parameters.Add("@status", OleDbType.Integer).Value = this.status;
                    cmd.Parameters.Add("@vector", OleDbType.VarWChar).Value = this.vector ?? (object)DBNull.Value;

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении документа: {ex.Message}");
            }
            finally
            {
                DBConnection.CloseConnection(connection);
            }
        }

        public void Delete()
        {
            OleDbConnection connection = DBConnection.Connection();

            try
            {
                string sql = "DELETE FROM [Документы] WHERE [Код] = @id";

                using (OleDbCommand cmd = new OleDbCommand(sql, connection))
                {
                    cmd.Parameters.Add("@id", OleDbType.Integer).Value = this.id;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении документа: {ex.Message}");
            }
            finally
            {
                DBConnection.CloseConnection(connection);
            }
        }
    }
}