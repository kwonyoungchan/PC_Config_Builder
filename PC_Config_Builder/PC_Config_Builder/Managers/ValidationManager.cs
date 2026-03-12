using PC_Config_Builder.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PC_Config_Builder.Managers
{
    public static class ValidationManager
    {
        /// <summary>
        /// 프로젝트 전체 설정을 검증하고, 오류가 있다면 에러 메시지 리스트를 반환합니다.
        /// 리스트의 카운트가 0이면 검증 통과(성공)입니다.
        /// </summary>
        public static List<string> ValidateProject(ProjectConfig config)
        {
            List<string> errorLogs = new List<string>();

            if (config == null || config.Groups == null)
            {
                errorLogs.Add("프로젝트 설정이 비어있습니다.");
                return errorLogs;
            }

            // 모든 PC 목록을 평탄화(Flatten)하여 가져오기
            var allPcs = config.Groups.SelectMany(g => g.Pcs).ToList();

            // 1. 로컬 포트 충돌 검사 (Local Port Conflict)
            CheckLocalPortConflicts(allPcs, errorLogs);

            // 2. 타겟 매칭 교차 검증 (Cross-Check)
            CheckTargetMatching(allPcs, errorLogs);

            return errorLogs;
        }

        private static void CheckLocalPortConflicts(List<PcNode> allPcs, List<string> errorLogs)
        {
            foreach (var pc in allPcs)
            {
                // 내부통신을 포함한 모든 엔드포인트의 Recv 포트를 가져옴 (0은 미설정으로 간주하여 제외할 수 있지만, 엄격하게 검사)
                var recvPorts = pc.Endpoints.Select(e => e.RecvPort).ToList();

                // 중복된 포트 찾기
                var duplicatePorts = recvPorts.GroupBy(p => p)
                                              .Where(g => g.Count() > 1)
                                              .Select(g => g.Key)
                                              .ToList();

                foreach (var port in duplicatePorts)
                {
                    errorLogs.Add($"[포트 충돌] PC '{pc.Name}'(IP: {pc.IpAddress}) 내부에서 수신(Recv) 포트 {port}번이 중복 사용되고 있습니다.");
                    pc.IsValid = false; // UI 표시용 플래그
                }
            }
        }

        private static void CheckTargetMatching(List<PcNode> allPcs, List<string> errorLogs)
        {
            foreach (var sourcePc in allPcs)
            {
                foreach (var ep in sourcePc.Endpoints)
                {
                    // 내부통신(Loopback)은 타겟 교차 검증에서 제외
                    if (ep.IsLoopback)
                        continue;

                    // 목적지 IP를 가진 타겟 PC 찾기
                    var targetPc = allPcs.FirstOrDefault(p => p.IpAddress == ep.IpAddress);

                    if (targetPc == null)
                    {
                        errorLogs.Add($"[타겟 누락] PC '{sourcePc.Name}'의 엔드포인트 '{ep.Name}'에 설정된 목적지 IP({ep.IpAddress})를 전체 PC 목록에서 찾을 수 없습니다.");
                        sourcePc.IsValid = false;
                        continue;
                    }

                    // 타겟 PC에 나(Source PC)를 바라보는 엔드포인트가 있는지 확인
                    var reverseEp = targetPc.Endpoints.FirstOrDefault(e => e.IpAddress == sourcePc.IpAddress);

                    if (reverseEp == null)
                    {
                        errorLogs.Add($"[연결 끊김] PC '{sourcePc.Name}'은 '{targetPc.Name}'을 향해 설정되어 있으나, '{targetPc.Name}'에는 '{sourcePc.Name}'({sourcePc.IpAddress})을 향한 설정이 없습니다.");
                        sourcePc.IsValid = false;
                        targetPc.IsValid = false;
                        continue;
                    }

                    // 통신 방향에 따른 포트 매칭 검사
                    if (ep.Direction == CommDirection.Duplex)
                    {
                        // 양방향: 내 Send = 타겟 Recv, 내 Recv = 타겟 Send 확인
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
                        // 단방향: 내 Send = 타겟 Recv 확인 (내가 쏘기만 함)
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