using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Text.Json.Serialization.Metadata;
using System.Reflection;
using System.Diagnostics;
using System.IO;

namespace ProjOb
{
    internal static class NetworkCon
    {

        //public static JsonSerializerOptions options = new JsonSerializerOptions
        //{
        //    IncludeFields = true,
        //    WriteIndented = true
        //};
        //static NetworkCon()
        //{
        //    var resolver = new DefaultJsonTypeInfoResolver();
        //    resolver.Modifiers.Add(typeInfo =>
        //    {
        //        var t = typeInfo.Type;

        //        // Jeżeli to interfejs, to rejestrujemy wszystkie jego implementacje
        //        if (t.IsInterface)
        //        {
        //            // Tworzymy opcje polimorfizmu z polem "$type"
        //            var polyOpts = new JsonPolymorphismOptions
        //            {
        //                TypeDiscriminatorPropertyName = "$type",
        //                IgnoreUnrecognizedTypeDiscriminators = false
        //            };

        //            // Szukamy we wszystkich załadowanych assembly klas, które implementują ten interfejs
        //            var implementations = AppDomain.CurrentDomain.GetAssemblies()
        //                .SelectMany(asm =>
        //                {
        //                    // obsłużmy potencjalne błędy przy ładowaniu typów
        //                    try { return asm.GetTypes(); }
        //                    catch (ReflectionTypeLoadException rtle) { return rtle.Types.Where(x => x != null)!; }
        //                    catch { return Array.Empty<Type>(); }
        //                })
        //                .Where(x =>
        //                    x is { IsClass: true, IsAbstract: false } &&
        //                    t.IsAssignableFrom(x)
        //                )
        //                .Distinct();

        //            // Dodaj każdą klasę jako pochodną z dyskryminatorem = nazwa typu
        //            foreach (var impl in implementations)
        //            {
        //                polyOpts.DerivedTypes.Add(new JsonDerivedType(impl, impl.Name));
        //            }

        //            typeInfo.PolymorphismOptions = polyOpts;
        //        }
        //    });

            //options = new JsonSerializerOptions
            //{
            //    WriteIndented = true,
            //    TypeInfoResolver = resolver,
            //    IncludeFields = true,
            //};
        //}
        public static void BulkRead(Stream stream, byte[] buffer, int offset, int count)
        {
            while (count > 0)
            {
                int read = stream.Read(buffer, offset, count);
                if (read <= 0)
                    throw new IOException("Połączenie zamknięte przedwcześnie");

                offset += read;
                count -= read;
            }
        }
        public static void SendJson<T>(NetworkStream stream, T obj)
        {
            string json = JsonSerializer.Serialize<T>(obj);
            byte[] payload = Encoding.UTF8.GetBytes(json);
            byte[] prefix = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(payload.Length));

            stream.Write(prefix, 0, prefix.Length);
            stream.Write(payload, 0, payload.Length);
        }
        public static T ReceiveJson<T>(NetworkStream stream)
        {
            byte[] prefix = new byte[4];
            BulkRead(stream, prefix, 0, 4);
            int length = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(prefix, 0));

            byte[] payload = new byte[length];
            BulkRead(stream, payload, 0, length);
            string json = Encoding.UTF8.GetString(payload);
            Debug.WriteLine(json);
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
