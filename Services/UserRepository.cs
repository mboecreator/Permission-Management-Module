using System.Collections.Generic;
using PermissionsModule.Shared;
using System.Data;
using PermissionsModule.Data;
using System;

namespace PermissionsModule.Web.Services
{
	public class UserRepository
	{
		private readonly string _connectionString;
		public UserRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public IEnumerable<UserDto> GetAllUsers()
		{
			var result = new List<UserDto>();
			try
			{
				using (var conn = AdoHelper.GetConnection(_connectionString))
				using (var cmd = conn.CreateCommand())
				{
					cmd.CommandText = "SELECT Id, Email, FirstName, LastName FROM Users LIMIT 100";
					using (var rdr = cmd.ExecuteReader())
					{
						while (rdr.Read())
						{
							result.Add(new UserDto
							{
								Id = Convert.ToInt32(rdr["Id"]),
								Email = rdr["Email"].ToString(),
								FirstName = rdr["FirstName"].ToString(),
								LastName = rdr["LastName"].ToString()
							});
						}
					}
				}
			}
			catch (Exception)
			{
				// ignore and return empty for demo
			}

			return result;
		}
	}
}

