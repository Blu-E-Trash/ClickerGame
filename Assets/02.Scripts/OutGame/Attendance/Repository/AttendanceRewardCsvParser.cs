using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;

// 서버가 준 출석 보상 CSV(day,type,amount)를 CsvHelper로 읽어 보상 표로 바꾸는 클래스.
public static class AttendanceRewardCsvParser
{
    // UTF-8 파일 맨 앞에 붙기도 하는 표식(BOM).
    private const char ByteOrderMark = '\uFEFF';

    public static bool TryParse(string csv, out AttendanceRewardTable table, out string error)
    {
        // 실패하면 표 없이 이유만 돌려준다.
        table = null;
        error = null;

        // 내용이 비어 있으면 읽을 것이 없다.
        if (string.IsNullOrWhiteSpace(csv))
        {
            error = "출석 보상 CSV가 비어 있습니다.";
            return false;
        }

        // 머리글로 열을 찾아 줄마다 보상 한 줄을 만든다. 숫자는 기기 언어와 상관없이 읽는다.
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        try
        {
            // 엑셀에서 내보낸 파일 맨 앞의 BOM을 떼어 첫 머리글이 「day」로 읽히게 한다.
            using StringReader reader = new StringReader(csv.TrimStart(ByteOrderMark));
            using CsvReader csvReader = new CsvReader(reader, CultureInfo.InvariantCulture);
            csvReader.Context.RegisterClassMap<AttendanceRewardRowMap>();
            foreach (AttendanceRewardRow row in csvReader.GetRecords<AttendanceRewardRow>())
            {
                rewards.Add(new AttendanceReward(row.Day, row.Type, row.Amount));
            }
        }
        catch (CsvHelperException exception)
        {
            // 열이 빠졌거나 값을 바꾸지 못했다.
            error = $"출석 보상 CSV를 읽지 못했습니다: {exception.Message}";
            return false;
        }

        // 읽은 표가 규칙(7일, 수량, 종류)에 맞는지 검사한다.
        AttendanceRewardTable parsed = new AttendanceRewardTable(rewards);
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(parsed);
        if (errors.Count > 0)
        {
            error = "출석 보상 CSV가 규칙에 맞지 않습니다.\n" + string.Join("\n", errors);
            return false;
        }

        // 통과한 표를 돌려준다.
        table = parsed;
        return true;
    }
}
