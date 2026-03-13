using PC_Config_Builder.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PC_Config_Builder.Managers
{
    public static class ValidationManager
    {
        public static List<string> ValidateProject(ProjectConfig config)
        {
            List<string> errorLogs = new List<string>();

            if (config == null || config.Groups == null)
            {
                errorLogs.Add("프로젝트 설정이 비어있습니다.");
                return errorLogs;
            }

            var allPcs = config.Groups.SelectMany(g => g.Pcs).ToList();

            CheckLocalPortConflicts(allPcs, errorLogs);
            CheckTargetMatching(allPcs, errorLogs);

            return errorLogs;
        }

        private static void CheckLocalPortConflicts(List<PcNode> allPcs, List<string> errorLogs)
        {
            foreach (var pc in allPcs)
            {
                // 로컬 내에서는 프로토콜(UDP/TCP)이 달라도 포트 번호가 같으면 충돌날 수 있으므로 엄격하게 통합 검사
                var recvPorts = pc.Endpoints.Where(e => e.RecvPort > 0).Select(e => e.RecvPort).ToList();

                var duplicatePorts = recvPorts.GroupBy(p => p)
                                              .Where(g => g.Count() > 1)
                                              .Select(g => g.Key)
                                              .ToList();

                foreach (var port in duplicatePorts)
                {
                    errorLogs.Add($"[포트 충돌] PC '{pc.Name}'(IP: {pc.IpAddress}) 내부에서 수신(Recv) 포트 {port}번이 중복 사용되고 있습니다.");
                    pc.IsValid = false;
                }
            }
        }

        private static void CheckTargetMatching(List<PcNode> allPcs, List<string> errorLogs)
        {
            foreach (var sourcePc in allPcs)
            {
                foreach (var ep in sourcePc.Endpoints)
                {
                    if (ep.IsLoopback)
                        continue;

                    var targetPc = allPcs.FirstOrDefault(p => p.IpAddress == ep.IpAddress);

                    if (targetPc == null)
                    {
                        errorLogs.Add($"[타겟 누락] PC '{sourcePc.Name}'의 통신 목적지 IP({ep.IpAddress})를 찾을 수 없습니다.");
                        sourcePc.IsValid = false;
                        continue;
                    }

                    var reverseEp = targetPc.Endpoints.FirstOrDefault(e => e.IpAddress == sourcePc.IpAddress);

                    if (reverseEp == null)
                    {
                        errorLogs.Add($"[연결 끊김] PC '{sourcePc.Name}'은 '{targetPc.Name}'을 향하나, '{targetPc.Name}'에는 나를 향한 설정이 없습니다.");
                        sourcePc.IsValid = false;
                        targetPc.IsValid = false;
                        continue;
                    }

                    // [NEW] 통신 타입 (UDP/TCP) 일치 검사
                    if (ep.Protocol != reverseEp.Protocol)
                    {
                        errorLogs.Add($"[프로토콜 불일치] PC '{sourcePc.Name}'과 '{targetPc.Name}' 간의 통신 타입이 다릅니다. " +
                                      $"(Source: {ep.Protocol} vs Target: {reverseEp.Protocol})");
                        sourcePc.IsValid = false;
                        targetPc.IsValid = false;
                        continue;
                    }

                    // 통신 방향에 따른 포트 매칭 검사
                    if (ep.Direction == CommDirection.Duplex)
                    {
                        if (ep.SendPort != reverseEp.RecvPort || ep.RecvPort != reverseEp.SendPort)
                        {
                            errorLogs.Add($"[포트 불일치] PC '{sourcePc.Name}'과 '{targetPc.Name}' 간의 양방향 포트가 맞지 않습니다. " +
                                          $"(Source Send:{ep.SendPort}/Recv:{ep.RecvPort} vs Target Send:{reverseEp.SendPort}/Recv:{reverseEp.RecvPort})");
                            sourcePc.IsValid = false;
                            targetPc.IsValid = false;
                        }
                    }
                    else if (ep.Direction == CommDirection.Simplex)
                    {
                        if (ep.SendPort != reverseEp.RecvPort)
                        {
                            errorLogs.Add($"[포트 불일치] PC '{sourcePc.Name}'에서 '{targetPc.Name}'로 향하는 단방향 포트가 맞지 않습니다. " +
                                          $"(Source Send:{ep.SendPort} vs Target Recv:{reverseEp.RecvPort})");
                            sourcePc.IsValid = false;
                            targetPc.IsValid = false;
                        }
                    }
                }
            }
        }
    }
}