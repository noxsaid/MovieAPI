import json
import os
import re
import sys
import xml.etree.ElementTree as ET
from pathlib import Path


RUNNER_TEMP = Path(os.environ.get("RUNNER_TEMP", ""))
REPORT_DIR = RUNNER_TEMP / "reports"


def markdown_cell(value):
    return str(value).replace("|", "\\|").replace("\r", " ").replace("\n", " ")


def outcome_label(outcome):
    return {
        "success": "Passed",
        "failure": "Failed",
        "cancelled": "Cancelled",
        "skipped": "Skipped",
    }.get(outcome, "Unknown")


def secrets_report():
    path = RUNNER_TEMP / "gitleaks.json"
    if not path.is_file():
        return ["Gitleaks did not produce a JSON report."]

    findings = json.loads(path.read_text(encoding="utf-8"))
    lines = [f"Findings: **{len(findings)}**."]
    if findings:
        lines.extend(
            [
                "",
                "| Rule | File | Line | Commit |",
                "|---|---|---:|---|",
            ]
        )
        for finding in findings:
            lines.append(
                "| "
                + " | ".join(
                    markdown_cell(finding.get(key, ""))
                    for key in ("RuleID", "File", "StartLine", "Commit")
                )
                + " |"
            )
        lines.extend(
            [
                "",
                "The report intentionally omits matched values. Rotate any confirmed credential.",
            ]
        )
    elif os.environ.get("OUTCOME") == "success":
        lines.append("No secrets were detected in the scanned Git history.")
    return lines


def dependency_report():
    path = RUNNER_TEMP / "audit.log"
    if not path.is_file():
        return ["NuGet audit output was not produced."]

    matches = [
        line.strip()
        for line in path.read_text(encoding="utf-8", errors="replace").splitlines()
        if re.search(r"\bNU190[0-5]\b", line)
    ]
    if matches:
        return ["NuGet audit findings:", "", *[f"- `{markdown_cell(line)}`" for line in matches]]
    if os.environ.get("OUTCOME") == "success":
        return ["Passed: no NuGet vulnerability or audit-data warnings were reported."]
    return ["The NuGet audit failed; no NU1900-NU1905 details were found in its log."]


def sast_report():
    path = RUNNER_TEMP / "sast-alerts.tsv"
    if not path.is_file():
        return ["The CodeQL gate did not produce an alerts file."]

    alerts = [line.split("\t") for line in path.read_text(encoding="utf-8").splitlines() if line]
    if not alerts and os.environ.get("OUTCOME") == "success":
        return ["Passed: no open CodeQL alerts were found."]
    if not alerts:
        return ["The CodeQL gate failed without producing alert details."]

    lines = ["Open CodeQL alerts:", "", "| Severity | Rule | Location |", "|---|---|---|"]
    for fields in alerts:
        severity, rule, location = (fields + ["", "", ""])[:3]
        lines.append(
            f"| {markdown_cell(severity)} | {markdown_cell(rule)} | {markdown_cell(location)} |"
        )
    return lines


def unit_report():
    path = RUNNER_TEMP / "unit.trx"
    if not path.is_file():
        return ["The unit test run did not produce a TRX report."]

    root = ET.parse(path).getroot()
    counters = next(
        (element for element in root.iter() if element.tag.endswith("Counters")),
        None,
    )
    if counters is None:
        return ["The unit test TRX report contains no test counters."]

    names = ("total", "passed", "failed", "notExecuted")
    values = [f"{name}: {counters.attrib.get(name, '0')}" for name in names]
    lines = ["Test results: " + ", ".join(values) + "."]
    failures = [
        element.attrib.get("testName", "Unnamed test")
        for element in root.iter()
        if element.tag.endswith("UnitTestResult") and element.attrib.get("outcome") == "Failed"
    ]
    if failures:
        lines.extend(["", "Failed tests:", *[f"- {markdown_cell(name)}" for name in failures]])
    return lines


def api_report():
    path = RUNNER_TEMP / "newman.json"
    if not path.is_file():
        return ["The API test run did not produce a Newman JSON report."]

    result = json.loads(path.read_text(encoding="utf-8"))
    run = result.get("run", {})
    stats = run.get("stats", {})
    assertions = stats.get("assertions", {})
    requests = stats.get("requests", {})
    lines = [
        f"Requests: {requests.get('total', 0)} total, {requests.get('failed', 0)} failed.",
        f"Assertions: {assertions.get('total', 0)} total, {assertions.get('failed', 0)} failed.",
    ]
    failures = run.get("failures", [])
    if failures:
        lines.extend(["", "Failure details:"])
        for failure in failures:
            source = failure.get("source") or {}
            name = source.get("name") or failure.get("at") or "Unnamed failure"
            error = failure.get("error") or {}
            error_name = error.get("name") or "Assertion failed"
            lines.append(f"- **{markdown_cell(name)}**: {markdown_cell(error_name)}")
    return lines


def overview_report():
    needs = json.loads(os.environ.get("NEEDS", "{}"))
    if not needs:
        return ["No job results were provided."]

    lines = ["| Job | Result |", "|---|---|"]
    for name, result in needs.items():
        lines.append(f"| {markdown_cell(name)} | {markdown_cell(result.get('result', 'unknown'))} |")
    return lines


REPORTS = {
    "secrets": ("Secret Scan", secrets_report),
    "dependencies": ("Dependency Scan", dependency_report),
    "sast": ("SAST (CodeQL)", sast_report),
    "unit": ("Unit Tests", unit_report),
    "api": ("API Tests", api_report),
    "overview": ("Pipeline Overview", overview_report),
}


def main():
    if len(sys.argv) != 2 or sys.argv[1] not in REPORTS:
        choices = ", ".join(REPORTS)
        raise SystemExit(f"Usage: report.py <{choices}>")

    kind = sys.argv[1]
    title, build_lines = REPORTS[kind]
    outcome = os.environ.get("OUTCOME")
    status = outcome_label(outcome) if outcome else "See job results"
    content = "\n".join([f"# {title}", "", f"**Status:** {status}", "", *build_lines()]) + "\n"

    REPORT_DIR.mkdir(parents=True, exist_ok=True)
    (REPORT_DIR / f"{kind}.md").write_text(content, encoding="utf-8")

    summary_path = os.environ.get("GITHUB_STEP_SUMMARY")
    if summary_path:
        with Path(summary_path).open("a", encoding="utf-8") as summary:
            summary.write(content + "\n")


if __name__ == "__main__":
    main()
