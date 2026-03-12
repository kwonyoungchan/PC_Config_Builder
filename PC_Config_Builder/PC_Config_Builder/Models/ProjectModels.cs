using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace PC_Config_Builder.Models
{
    // 1. 최상위 프로젝트 설정 클래스
    [XmlRoot("ProjectConfig")]
    public class ProjectConfig
    {
        [XmlElement("Metadata")]
        public ProjectMetadata Metadata { get; set; } = new ProjectMetadata();

        [XmlArray("Groups")]
        [XmlArrayItem("Group")]
        public List<PcGroup> Groups { get; set; } = new List<PcGroup>();
    }

    // 2. 메타데이터 (버전 및 빌드 정보)
    public class ProjectMetadata
    {
        public string ProjectName { get; set; } = "NewProject";
        public string Description { get; set; } = "";

        // 요구사항: 버전 작성 규칙은 "프로젝트명_날짜"
        public string Version { get; set; } = "";
        public string BuildDate { get; set; } = "";
    }

    // 3. 그룹 정보
    public class PcGroup
    {
        [XmlAttribute("Name")]
        public string Name { get; set; } = "new_group";

        [XmlAttribute("Description")]
        public string Description { get; set; } = "";

        [XmlAttribute("Color")]
        public string ColorHex { get; set; } = "#FFFFFF"; // 기본 색상 (흰색)

        [XmlArray("PcNodes")]
        [XmlArrayItem("PcNode")]
        public List<PcNode> Pcs { get; set; } = new List<PcNode>();
    }

    // 4. PC 정보 (카드 UI 1개에 대응)
    public class PcNode
    {
        [XmlAttribute("Name")]
        public string Name { get; set; } = "New_PC";

        [XmlAttribute("IpAddress")]
        public string IpAddress { get; set; } = "192.168.0.1";

        // UI 표현을 위한 상태값 (XML 저장 시에는 제외)
        [XmlIgnore]
        public bool IsValid { get; set; } = true;

        [XmlArray("Endpoints")]
        [XmlArrayItem("Endpoint")]
        public List<EndpointConfig> Endpoints { get; set; } = new List<EndpointConfig>();
    }

    // 통신 방향 열거형
    public enum CommDirection
    {
        [XmlEnum("Simplex")]
        Simplex, // 단방향 (Tx Only)

        [XmlEnum("Duplex")]
        Duplex   // 양방향 (Tx/Rx)
    }

    // 5. 엔드포인트 정보 (우측 패널 동적 행 1개에 대응)
    public class EndpointConfig
    {
        [XmlAttribute("Name")]
        public string Name { get; set; } = "New_Endpoint";

        [XmlAttribute("Direction")]
        public CommDirection Direction { get; set; } = CommDirection.Duplex;

        [XmlAttribute("IsLoopback")]
        public bool IsLoopback { get; set; } = false;

        [XmlAttribute("IpAddress")]
        public string IpAddress { get; set; } = "";

        [XmlAttribute("RecvPort")]
        public int RecvPort { get; set; } = 0;

        [XmlAttribute("SendPort")]
        public int SendPort { get; set; } = 0;
    }
}