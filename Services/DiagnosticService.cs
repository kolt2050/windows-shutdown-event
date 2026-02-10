using System;
using System.Collections.Generic;

namespace WinShutdownMonitor.Services
{
    public class DiagnosticService
    {
        private static readonly Dictionary<int, string> EventIdTips = new()
        {
            { 6008, "Система была выключена внезапно. Обычно это происходит из-за сбоя питания, отключения кабеля или критического сбоя оборудования (BSOD). Проверьте блок питания и убедитесь, что процессор не перегревается." },
            { 41, "Ошибка Kernel-Power: Система перезагрузилась, не завершив работу полностью. Это может произойти, если компьютер перестал отвечать, произошел сбой или внезапно пропало питание. Если это происходит часто, проверьте стабильность оборудования и выполните команду 'sfc /scannow' в командной строке." }
        };

        private static readonly Dictionary<uint, string> ReasonCodeTips = new()
        {
            { 0x00010000, "Ошибка оборудования: Возможно, один из компонентов компьютера выходит из строя. Попробуйте запустить диагностику памяти Windows (mdsched.exe)." },
            { 0x00060000, "Сбой питания: Система потеряла питание. Проверьте батарею (если это ноутбук), розетку или ИБП." },
            { 0x0000000F, "Синий экран (BSOD): Система завершила работу с критической ошибкой. Проверьте файлы дампов в C:\\Windows\\Minidump для детального анализа." },
            { 0x0000000B, "Кабель отключен: Питание было физически прервано." },
            { 0x0000000C, "Проблема окружения: Вероятно, скачок напряжения или сильный перегрев. Проверьте вентиляцию и температуру в помещении." },
            { 0x0000000D, "Ошибка драйвера: Драйвер устройства вызвал зависание системы. Обновите драйверы видеокарты и чипсета." }
        };

        public string GetTipByEventId(int eventId)
        {
            return EventIdTips.TryGetValue(eventId, out var tip) ? tip : string.Empty;
        }

        public string GetTipByReasonCode(uint reasonCode)
        {
            foreach (var key in ReasonCodeTips.Keys)
            {
                if ((reasonCode & key) == key) return ReasonCodeTips[key];
            }
            return string.Empty;
        }

        public string GetGeneralRecommendation(int eventId)
        {
            if (eventId == 6008 || eventId == 41)
            {
                return "Общие рекомендации:\n1. Выполните 'sfc /scannow' в командной строке от имени администратора.\n2. Проверьте температуру через HWMonitor.\n3. Запустите 'mdsched.exe' для проверки оперативной памяти.\n4. Обновите Windows и драйверы.";
            }
            return "Специфических рекомендаций нет. Система обработала событие в штатном режиме.";
        }
    }
}
