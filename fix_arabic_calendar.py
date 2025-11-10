#!/usr/bin/env python3
# -*- coding: utf-8 -*-

import os

file_path = "src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/InternalAuditSchedules/CreateOrEdit.js"

# Read the original file
with open(file_path, 'r', encoding='utf-8') as f:
    content = f.read()

# Replace corrupted Arabic text with correct UTF-8 Arabic
replacements = {
    "applyLabel: '?????',": "applyLabel: 'تطبيق',",
    "cancelLabel: '?????',": "cancelLabel: 'إلغاء',",
    "fromLabel: '??',": "fromLabel: 'من',",
    "toLabel: '???',": "toLabel: 'إلى',",
    "customRangeLabel: '????',": "customRangeLabel: 'مخصص',",
    "weekLabel: '?????',": "weekLabel: 'أسبوع',",
    "daysOfWeek: ['???', '?????', '??????', '??????', '????', '????', '???'],": "daysOfWeek: ['أحد', 'إثنين', 'ثلاثاء', 'أربعاء', 'خميس', 'جمعة', 'سبت'],",
    "monthNames: ['?????', '??????', '????', '?????', '????', '?????', '?????', '?????', '??????', '??????', '??????', '??????'],": "monthNames: ['يناير', 'فبراير', 'مارس', 'أبريل', 'مايو', 'يونيو', 'يوليو', 'أغسطس', 'سبتمبر', 'أكتوبر', 'نوفمبر', 'ديسمبر'],"
}

# Apply replacements
for old, new in replacements.items():
    content = content.replace(old, new)

# Write the fixed content back
with open(file_path, 'w', encoding='utf-8') as f:
    f.write(content)

print("✅ Arabic calendar text fixed successfully!")
print("File:", file_path)
