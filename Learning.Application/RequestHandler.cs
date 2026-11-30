using Learning.Application.DTO;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Learning.Application
{
    public static class RequestHandler
    {
        public static string ComputeRequestHash(CreateOrderDTO dto)
        {
            var json = JsonSerializer.Serialize(dto);
            var bytes = Encoding.UTF8.GetBytes(json);

            var hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
