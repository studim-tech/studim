package main

import "time"

// FormatTime converts an RFC3339 timestamp to a human-readable format
func FormatTime(timeStr string) string {
	t, err := time.Parse(time.RFC3339, timeStr)
	if err != nil {
		return timeStr
	}
	return t.Format("2006-01-02 15:04")
}
