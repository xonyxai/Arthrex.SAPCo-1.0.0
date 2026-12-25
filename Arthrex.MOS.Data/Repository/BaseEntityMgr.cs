using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Arthrex.MOS.Data.Repository
{
    public class BaseEntityMgr
    {

        /// <summary>
        /// Constrcutor
        /// </summary>
        public BaseEntityMgr()
        {
        }

        /// <summary>
        /// Seed the database tables
        /// </summary>
        public void CreateSeedData()
        {

            using (var context = new ERPContext())
            {

            }


        }

        /// <summary>
        /// GetMigrationIdList
        /// </summary>
        /// <returns></returns>
        public List<string> GetMigrationIdList()
        {

            List<string> migrationIdList = null;

            try
            {
                using (var context = new ERPContext())
                {
                    using (context.Database.Connection)
                    {
                        context.Database.Connection.Open();
                        var cmd = context.Database.Connection.CreateCommand();
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = $"Select MigrationId From __MigrationHistory";

                        var reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            migrationIdList = new List<string>();
                            while (reader.Read())
                            {
                                migrationIdList.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

                return migrationIdList;
            }

            return migrationIdList;

        }

        /// <summary>
        /// DecompressEDMX
        /// </summary>
        public void DecompressEdmx(string migrationId)
        {
            try
            {

                using (var context = new ERPContext())
                {

                    using (context.Database.Connection)
                    {
                        context.Database.Connection.Open();
                        var cmd = context.Database.Connection.CreateCommand();
                        cmd.CommandText = $"Select Model From __MigrationHistory Where MigrationId = '{migrationId}'";
                        cmd.CommandType = CommandType.Text;

                        var modelBase64 = (byte[])cmd.ExecuteScalar();
                        // string base64String = Convert.ToBase64String(modelBase64, 0, modelBase64.Length);

                        byte[] uncompressed;  // = Decompress(bytes);

                        using (GZipStream stream = new GZipStream(new MemoryStream(modelBase64), CompressionMode.Decompress))
                        {
                            const int size = 4096;
                            byte[] buffer = new byte[size];

                            using (MemoryStream memory = new MemoryStream())
                            {
                                int count = 0;
                                do
                                {
                                    count = stream.Read(buffer, 0, size);
                                    if (count > 0)
                                    {
                                        memory.Write(buffer, 0, count);
                                    }
                                }

                                while (count > 0);
                                uncompressed = memory.ToArray();
                            }
                        }

                        var edmx = Encoding.UTF8.GetString(uncompressed);
                        File.WriteAllText($"{migrationId}.xml", edmx);

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// GenerateEntityDiagram
        /// </summary>
        public void GenerateEntityDiagram()
        {
            try
            {
                using (var ctx = new ERPContext())
                {
                    using (var writer = new XmlTextWriter(@"ERPModel.edmx", Encoding.Default))
                    {
                        EdmxWriter.WriteEdmx(ctx, writer);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
