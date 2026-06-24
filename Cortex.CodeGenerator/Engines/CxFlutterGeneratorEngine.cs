using Cortex.Studio.Global.Classes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.CodeGenerator.Engines
{
    public class CxFlutterComponentExport
    {
        public string? Id { get; set; }
        public string Component { get; set; }
        public Dictionary<string, dynamic>? Properties { get; set; }
        public object? Style { get; set; }
        public Dictionary<string, dynamic>? Outputs { get; set; }
        public List<CxFlutterComponentExport>? Children { get; set; }
    }

    public class CxFlutterPageExport
    {
        public int Version { get; set; }
        public string PageName { get; set; }
        public string ModuleName { get; set; }
        public List<CxFlutterComponentExport> RootChildren { get; set; }
    }

    public static class CxFlutterGeneratorEngine
    {
        public static void Generate(CxPageMetadata pgMeta, string pjPath)
        {
            var flutterMeta = TransformToFlutterDialect(pgMeta);

            var dirPath = Path.Combine(pjPath, flutterMeta.ModuleName);
            var filePath = Path.Combine(dirPath, $"{flutterMeta.PageName}.json");

            if (!Directory.Exists(dirPath)) Directory.CreateDirectory(dirPath);

            var json = JsonConvert.SerializeObject(flutterMeta, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        private static CxFlutterPageExport TransformToFlutterDialect(CxPageMetadata original)
        {
            return new CxFlutterPageExport
            {
                Version = original.Version,
                PageName = original.PageName,
                ModuleName = original.ModuleName,
                // Mapeamos a lista de filhos do Root diretamente
                RootChildren = original.Root.Children.Select(MapComponent).ToList()
            };
        }

        private static CxFlutterComponentExport MapComponent(CxComponentMetadata node)
        {
            // Tradução de propriedades e estilos para o "idioma" Flutter
            var flutterProps = FlutterPropertyMapper.Translate(node.Component, node.Properties);
            var flutterStyle = FlutterStyleMapper.Translate(node.Style);

            return new CxFlutterComponentExport
            {
                Id = node.Id,
                Component = node.Component,
                Properties = flutterProps,
                Style = flutterStyle, // Agora aceita o Dictionary sem erro de cast
                Outputs = node.Outputs,
                Children = node.Children?.Select(MapComponent).ToList()
            };
        }

        public static bool VerifyChanged(CxPageMetadata old, CxPageMetadata verify)
        {
            Debug.WriteLine(JsonConvert.SerializeObject(old));
            Debug.WriteLine("\n\n\n");
            Debug.WriteLine(JsonConvert.SerializeObject(verify));
            if (JsonConvert.SerializeObject(old) != JsonConvert.SerializeObject(verify)) return true;
            return false;
        }

        public static CxPageMetadata GetFormByName(string modulo, string formName, string pjPath)
        {
            var path = $"{pjPath}\\{modulo}\\{formName}";
            if (!File.Exists($"{path}.json")) return new CxPageMetadata();
            var cod = File.ReadAllText($"{path}.json");
            return JsonConvert.DeserializeObject<CxPageMetadata>(cod);
        }

        public static class FlutterPropertyMapper
        {
            public static Dictionary<string, dynamic> Translate(string component, Dictionary<string, dynamic> props)
            {
                if (props == null) return new Dictionary<string, dynamic>();

                var translated = new Dictionary<string, dynamic>(props);

                // Normalização de Grid Web para Flex Mobile
                if (translated.ContainsKey("Size"))
                {
                    int webSize = Convert.ToInt32(translated["Size"]);
                    translated["mobileFlex"] = webSize >= 12 ? "full" : "half";
                }

                switch (component)
                {
                    case "at-date-time-picker":
                        if (!translated.ContainsKey("pickerMode"))
                            translated["pickerMode"] = "bottomSheet";
                        break;

                    case "at-grid-table":
                        translated["renderMode"] = "list-tiles";
                        break;
                }

                return translated;
            }
        }

        public static class FlutterStyleMapper
        {
            // Retorna object para permitir flexibilidade total no JSON
            public static object Translate(CxStyleSheet style)
            {
                if (style == null) return null;

                // Aqui você monta o mapa de estilos que o Flutter entende
                return new Dictionary<string, dynamic>
                {
                    ["borderRadius"] = style.Border?.Radius ?? 8.0,
                    ["backgroundColor"] = style.BackgroundColor ?? "#FFFFFF",
                    ["elevation"] = style.Effects != null ? 2.0 : 0.0,
                    ["padding"] = 16.0
                };
            }
        }
    }
}
