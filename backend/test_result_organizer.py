"""
Test Result Organizer - Manages test case storage and organization
Organizes tests by type (smoke/regression) with timestamped logs and artifacts
"""

import os
from pathlib import Path
from datetime import datetime
from typing import Dict, Optional, List
import shutil


class TestResultOrganizer:
    """Organizes test cases, results, logs, screenshots, and reports"""

    def __init__(self, project_root: Optional[Path] = None):
        """
        Initialize the test result organizer

        Args:
            project_root: Root directory of the project (defaults to parent of backend)
        """
        if project_root is None:
            # Check if running in Docker (backend code is at /app/)
            current_file = Path(__file__)
            if current_file.parent == Path('/app'):
                # In Docker: tests are mounted at /app/tests
                self.project_root = Path('/app')
            else:
                # On host: use parent of backend directory
                self.project_root = current_file.parent.parent
        else:
            self.project_root = Path(project_root)

        self.tests_dir = self.project_root / "tests"
        self._ensure_directory_structure()

    def _ensure_directory_structure(self):
        """Ensure the base directory structure exists"""
        for test_type in ["smoke_tests", "regression_tests"]:
            test_type_dir = self.tests_dir / test_type

            # Create subdirectories
            (test_type_dir / "generated").mkdir(parents=True, exist_ok=True)
            (test_type_dir / "results" / "logs").mkdir(parents=True, exist_ok=True)
            (test_type_dir / "results" / "reports").mkdir(parents=True, exist_ok=True)
            (test_type_dir / "results" / "screenshots").mkdir(parents=True, exist_ok=True)
            (test_type_dir / "results" / "execution_time").mkdir(parents=True, exist_ok=True)

    def get_test_directory(self, test_type: str) -> Path:
        """
        Get the base directory for a test type

        Args:
            test_type: Either 'smoke' or 'regression'

        Returns:
            Path to the test type directory
        """
        test_type_normalized = f"{test_type}_tests" if not test_type.endswith("_tests") else test_type
        return self.tests_dir / test_type_normalized

    def get_test_file_path(self, test_name: str, test_type: str) -> Path:
        """
        Get the path where a test file should be stored

        Args:
            test_name: Name of the test
            test_type: Either 'smoke' or 'regression'

        Returns:
            Path where the test .cs file should be saved
        """
        test_dir = self.get_test_directory(test_type)
        return test_dir / "generated" / f"{test_name}.cs"

    def save_test_file(self, test_name: str, test_type: str, content: str) -> Path:
        """
        Save a generated test file to the appropriate location

        Args:
            test_name: Name of the test
            test_type: Either 'smoke' or 'regression'
            content: Content of the test file

        Returns:
            Path where the file was saved
        """
        test_file_path = self.get_test_file_path(test_name, test_type)
        test_file_path.parent.mkdir(parents=True, exist_ok=True)
        test_file_path.write_text(content)
        return test_file_path

    def get_test_results_dir(self, test_name: str, test_type: str) -> Path:
        """
        Get the directory where test results should be stored
        Each test case gets its own folder containing logs, screenshots, and reports

        Args:
            test_name: Name of the test
            test_type: Either 'smoke' or 'regression'

        Returns:
            Path to the test results directory
        """
        test_dir = self.get_test_directory(test_type)
        test_results_dir = test_dir / "results" / test_name
        test_results_dir.mkdir(parents=True, exist_ok=True)

        # Create subdirectories for this specific test
        (test_results_dir / "logs").mkdir(exist_ok=True)
        (test_results_dir / "reports").mkdir(exist_ok=True)
        (test_results_dir / "screenshots").mkdir(exist_ok=True)
        (test_results_dir / "execution_time").mkdir(exist_ok=True)

        return test_results_dir

    def save_log(self, test_name: str, test_type: str, log_content: str,
                 timestamp: Optional[datetime] = None) -> Path:
        """
        Save a test execution log with timestamp

        Args:
            test_name: Name of the test
            test_type: Either 'smoke' or 'regression'
            log_content: Content of the log
            timestamp: Optional timestamp (defaults to now)

        Returns:
            Path where the log was saved
        """
        if timestamp is None:
            timestamp = datetime.now()

        results_dir = self.get_test_results_dir(test_name, test_type)
        timestamp_str = timestamp.strftime("%Y%m%d_%H%M%S")
        log_filename = f"{test_name}_Log_{timestamp_str}.html"
        log_path = results_dir / "logs" / log_filename
        log_path.write_text(log_content)
        return log_path

    def save_report(self, test_name: str, test_type: str, report_content: str,
                    timestamp: Optional[datetime] = None) -> Path:
        """
        Save a test report with timestamp

        Args:
            test_name: Name of the test
            test_type: Either 'smoke' or 'regression'
            report_content: Content of the report
            timestamp: Optional timestamp (defaults to now)

        Returns:
            Path where the report was saved
        """
        if timestamp is None:
            timestamp = datetime.now()

        results_dir = self.get_test_results_dir(test_name, test_type)
        timestamp_str = timestamp.strftime("%Y%m%d_%H%M%S")
        report_filename = f"{test_name}_Report_{timestamp_str}.html"
        report_path = results_dir / "reports" / report_filename
        report_path.write_text(report_content)
        return report_path

    def save_screenshot(self, test_name: str, test_type: str, screenshot_path: Path,
                        description: str = "", timestamp: Optional[datetime] = None) -> Path:
        """
        Save a screenshot with timestamp

        Args:
            test_name: Name of the test
            test_type: Either 'smoke' or 'regression'
            screenshot_path: Path to the screenshot file to copy
            description: Optional description for the screenshot
            timestamp: Optional timestamp (defaults to now)

        Returns:
            Path where the screenshot was saved
        """
        if timestamp is None:
            timestamp = datetime.now()

        results_dir = self.get_test_results_dir(test_name, test_type)
        timestamp_str = timestamp.strftime("%Y%m%d_%H%M%S")

        # Create filename with test name, description, and timestamp
        if description:
            screenshot_filename = f"{test_name}_{description}_{timestamp_str}.png"
        else:
            screenshot_filename = f"{test_name}_{timestamp_str}.png"

        destination = results_dir / "screenshots" / screenshot_filename

        # Copy the screenshot
        if screenshot_path.exists():
            shutil.copy2(screenshot_path, destination)

        return destination

    def save_execution_time(self, test_name: str, test_type: str,
                           execution_data: Dict, timestamp: Optional[datetime] = None) -> Path:
        """
        Save execution time and performance data

        Args:
            test_name: Name of the test
            test_type: Either 'smoke' or 'regression'
            execution_data: Dictionary containing execution metrics
            timestamp: Optional timestamp (defaults to now)

        Returns:
            Path where the execution data was saved
        """
        if timestamp is None:
            timestamp = datetime.now()

        results_dir = self.get_test_results_dir(test_name, test_type)
        timestamp_str = timestamp.strftime("%Y%m%d_%H%M%S")

        import json
        execution_filename = f"{test_name}_Execution_{timestamp_str}.json"
        execution_path = results_dir / "execution_time" / execution_filename

        # Add timestamp to the data
        execution_data["timestamp"] = timestamp.isoformat()
        execution_data["test_name"] = test_name
        execution_data["test_type"] = test_type

        execution_path.write_text(json.dumps(execution_data, indent=2))
        return execution_path

    def list_test_files(self, test_type: str) -> List[Dict]:
        """
        List all test files for a given type

        Args:
            test_type: Either 'smoke' or 'regression'

        Returns:
            List of test file information dictionaries
        """
        test_dir = self.get_test_directory(test_type)
        generated_dir = test_dir / "generated"

        if not generated_dir.exists():
            return []

        tests = []
        for test_file in generated_dir.glob("*.cs"):
            if test_file.stem in ["GlobalUsings", "TestLogger", "TestBase"]:
                continue

            # Get results info from organized structure
            results_dir = test_dir / "results" / test_file.stem

            log_count = 0
            report_count = 0
            screenshot_count = 0
            execution_count = 0

            if results_dir.exists():
                # Check organized subdirectories
                logs_dir = results_dir / "logs"
                reports_dir = results_dir / "reports"
                screenshots_dir = results_dir / "screenshots"
                execution_dir = results_dir / "execution_time"

                if logs_dir.exists():
                    log_count = len(list(logs_dir.glob("*.html")))
                if reports_dir.exists():
                    report_count = len(list(reports_dir.glob("*.html")))
                if screenshots_dir.exists():
                    screenshot_count = len(list(screenshots_dir.glob("*.png")))
                if execution_dir.exists():
                    execution_count = len(list(execution_dir.glob("*.json")))

                # LEGACY: Also check for files directly in results_dir
                # (build.log, test_output.log, etc.)
                if log_count == 0:
                    # Count .log and .html files in the results directory
                    direct_logs = list(results_dir.glob("*.log")) + list(results_dir.glob("*.html"))
                    log_count = len(direct_logs)

            # LEGACY: Check build output directory for screenshots
            build_output_dir = test_dir / "bin" / "Debug" / "net8.0"
            if screenshot_count == 0 and build_output_dir.exists():
                # Look for screenshots with test name prefix
                legacy_screenshots = list(build_output_dir.glob(f"{test_file.stem}_*.png"))
                screenshot_count = len(legacy_screenshots)

                # Also check screenshots subdirectory in build output
                screenshots_subdir = build_output_dir / "screenshots" / test_file.stem
                if screenshots_subdir.exists():
                    screenshot_count += len(list(screenshots_subdir.glob("*.png")))

            # Get latest execution time if available
            latest_execution_time = None
            execution_dir = results_dir / "execution_time" if results_dir.exists() else None
            if execution_dir and execution_dir.exists():
                execution_files = sorted(execution_dir.glob("*.json"), key=lambda x: x.stat().st_mtime, reverse=True)
                if execution_files:
                    try:
                        import json
                        exec_data = json.loads(execution_files[0].read_text())
                        latest_execution_time = exec_data.get("total_time_seconds")
                    except:
                        pass

            tests.append({
                "name": test_file.stem,
                "path": str(test_file),
                "test_type": test_type,
                "log_count": log_count,
                "report_count": report_count,
                "screenshot_count": screenshot_count,
                "execution_count": execution_count,
                "last_modified": datetime.fromtimestamp(test_file.stat().st_mtime).isoformat(),
                "status": "executed" if (log_count > 0 or screenshot_count > 0) else "generated",
                "execution_time_seconds": latest_execution_time
            })

        return tests

    def get_test_artifacts(self, test_name: str, test_type: str) -> Dict:
        """
        Get all artifacts (logs, reports, screenshots, execution data) for a test
        Also checks legacy locations for backward compatibility

        Args:
            test_name: Name of the test
            test_type: Either 'smoke' or 'regression'

        Returns:
            Dictionary with lists of all artifact paths
        """
        test_dir = self.get_test_directory(test_type)
        results_dir = self.get_test_results_dir(test_name, test_type)

        artifacts = {
            "logs": [],
            "reports": [],
            "screenshots": [],
            "execution_data": []
        }

        # Collect logs from organized structure
        logs_dir = results_dir / "logs"
        if logs_dir.exists():
            for log_file in sorted(logs_dir.glob("*.html"), key=lambda x: x.stat().st_mtime, reverse=True):
                artifacts["logs"].append({
                    "path": str(log_file),
                    "filename": log_file.name,
                    "timestamp": datetime.fromtimestamp(log_file.stat().st_mtime).isoformat()
                })

        # LEGACY: Also check for logs directly in results_dir
        if len(artifacts["logs"]) == 0 and results_dir.exists():
            for log_file in sorted(results_dir.glob("*.log"), key=lambda x: x.stat().st_mtime, reverse=True):
                artifacts["logs"].append({
                    "path": str(log_file),
                    "filename": log_file.name,
                    "timestamp": datetime.fromtimestamp(log_file.stat().st_mtime).isoformat(),
                    "legacy": True
                })
            for log_file in sorted(results_dir.glob("*.html"), key=lambda x: x.stat().st_mtime, reverse=True):
                artifacts["logs"].append({
                    "path": str(log_file),
                    "filename": log_file.name,
                    "timestamp": datetime.fromtimestamp(log_file.stat().st_mtime).isoformat(),
                    "legacy": True
                })

        # Collect reports
        reports_dir = results_dir / "reports"
        if reports_dir.exists():
            for report_file in sorted(reports_dir.glob("*.html"), key=lambda x: x.stat().st_mtime, reverse=True):
                artifacts["reports"].append({
                    "path": str(report_file),
                    "filename": report_file.name,
                    "timestamp": datetime.fromtimestamp(report_file.stat().st_mtime).isoformat()
                })

        # Collect screenshots from organized structure
        screenshots_dir = results_dir / "screenshots"
        if screenshots_dir.exists():
            for screenshot_file in sorted(screenshots_dir.glob("*.png"), key=lambda x: x.stat().st_mtime, reverse=True):
                artifacts["screenshots"].append({
                    "path": str(screenshot_file),
                    "filename": screenshot_file.name,
                    "timestamp": datetime.fromtimestamp(screenshot_file.stat().st_mtime).isoformat()
                })

        # LEGACY: Check build output directory for screenshots
        build_output_dir = test_dir / "bin" / "Debug" / "net8.0"
        if len(artifacts["screenshots"]) == 0 and build_output_dir.exists():
            # Look for screenshots with test name prefix in build output
            for screenshot_file in sorted(build_output_dir.glob(f"{test_name}_*.png"), key=lambda x: x.stat().st_mtime, reverse=True):
                artifacts["screenshots"].append({
                    "path": str(screenshot_file),
                    "filename": screenshot_file.name,
                    "timestamp": datetime.fromtimestamp(screenshot_file.stat().st_mtime).isoformat(),
                    "legacy": True
                })

            # Also check screenshots subdirectory in build output
            screenshots_subdir = build_output_dir / "screenshots" / test_name
            if screenshots_subdir.exists():
                for screenshot_file in sorted(screenshots_subdir.glob("*.png"), key=lambda x: x.stat().st_mtime, reverse=True):
                    artifacts["screenshots"].append({
                        "path": str(screenshot_file),
                        "filename": screenshot_file.name,
                        "timestamp": datetime.fromtimestamp(screenshot_file.stat().st_mtime).isoformat(),
                        "legacy": True
                    })

        # Collect execution data
        execution_dir = results_dir / "execution_time"
        if execution_dir.exists():
            for exec_file in sorted(execution_dir.glob("*.json"), key=lambda x: x.stat().st_mtime, reverse=True):
                import json
                try:
                    exec_data = json.loads(exec_file.read_text())
                    artifacts["execution_data"].append({
                        "path": str(exec_file),
                        "filename": exec_file.name,
                        "timestamp": exec_data.get("timestamp", datetime.fromtimestamp(exec_file.stat().st_mtime).isoformat()),
                        "data": exec_data
                    })
                except Exception:
                    pass

        return artifacts

    def cleanup_old_artifacts(self, test_name: str, test_type: str, keep_latest: int = 5):
        """
        Clean up old artifacts, keeping only the latest N of each type

        Args:
            test_name: Name of the test
            test_type: Either 'smoke' or 'regression'
            keep_latest: Number of latest artifacts to keep (default: 5)
        """
        results_dir = self.get_test_results_dir(test_name, test_type)

        for artifact_type in ["logs", "reports", "screenshots", "execution_time"]:
            artifact_dir = results_dir / artifact_type
            if not artifact_dir.exists():
                continue

            # Get all files sorted by modification time (newest first)
            if artifact_type == "execution_time":
                files = sorted(artifact_dir.glob("*.json"), key=lambda x: x.stat().st_mtime, reverse=True)
            elif artifact_type == "screenshots":
                files = sorted(artifact_dir.glob("*.png"), key=lambda x: x.stat().st_mtime, reverse=True)
            else:
                files = sorted(artifact_dir.glob("*.html"), key=lambda x: x.stat().st_mtime, reverse=True)

            # Delete files beyond keep_latest
            for old_file in files[keep_latest:]:
                try:
                    old_file.unlink()
                    print(f"Cleaned up old artifact: {old_file.name}")
                except Exception as e:
                    print(f"Failed to delete {old_file.name}: {e}")
