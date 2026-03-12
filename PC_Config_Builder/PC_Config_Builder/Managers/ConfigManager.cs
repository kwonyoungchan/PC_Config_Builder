using PC_Config_Builder.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace PC_Config_Builder.Managers
{
    public static class ConfigManager
    {
        // 프로그램 실행 위치 하위의 Projects 폴더 경로
        private static readonly string ProjectDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Projects");

        // 정적 생성자: 클래스 최초 호출 시 폴더 생성
        static ConfigManager()
        {
            if (!Directory.Exists(ProjectDirectory))
            {
                Directory.CreateDirectory(ProjectDirectory);
            }
        }

        /// <summary>
        /// Projects 폴더 내의 저장된 XML 파일 목록(이름)을 반환합니다. (불러오기 드롭박스용)
        /// </summary>
        public static List<string> GetSavedProjectFiles()
        {
            var files = Directory.GetFiles(ProjectDirectory, "*.xml");
            return files.Select(Path.GetFileNameWithoutExtension).ToList();
        }

        /// <summary>
        /// 검증 없이 현재 상태를 임시 저장합니다.
        /// </summary>
        public static bool SaveTempConfig(ProjectConfig config, string fileName)
        {
            try
            {
                string filePath = Path.Combine(ProjectDirectory, $"{fileName}_temp.xml");
                SerializeXml(config, filePath);
                return true;
            }
            catch (Exception ex)
            {
                // 실제 구현 시 로깅 처리 (예: MessageBox.Show(ex.Message))
                return false;
            }
        }

        /// <summary>
        /// 검증을 통과한 최종 데이터를 메타데이터와 함께 빌드(Export)합니다.
        /// </summary>
        public static bool BuildFinalConfig(ProjectConfig config)
        {
            try
            {
                // 메타데이터 자동 기입: 프로젝트명_날짜 및 시간
                string dateString = DateTime.Now.ToString("yyyyMMdd");
                string timeString = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                config.Metadata.Version = $"{config.Metadata.ProjectName}_{dateString}";
                config.Metadata.BuildDate = timeString;

                string filePath = Path.Combine(ProjectDirectory, $"{config.Metadata.Version}.xml");
                SerializeXml(config, filePath);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 선택한 XML 파일을 읽어 ProjectConfig 객체로 반환합니다.
        /// </summary>
        public static ProjectConfig LoadConfig(string fileName)
        {
            string filePath = Path.Combine(ProjectDirectory, $"{fileName}.xml");

            if (!File.Exists(filePath))
            {
                // _temp 파일이 있는지 한 번 더 확인
                filePath = Path.Combine(ProjectDirectory, $"{fileName}_temp.xml");
                if (!File.Exists(filePath))
                    return null;
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(ProjectConfig));
                using (StreamReader reader = new StreamReader(filePath))
                {
                    return (ProjectConfig)serializer.Deserialize(reader);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        // 공통 XML 직렬화 메서드
        private static void SerializeXml(ProjectConfig config, string filePath)
        {
            // XML을 예쁘게 줄바꿈 및 들여쓰기 처리
            XmlSerializerNamespaces emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
            XmlSerializer serializer = new XmlSerializer(typeof(ProjectConfig));

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, config, emptyNamespaces);
            }
        }
    }
}