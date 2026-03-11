sqlcmd -S "localhost\SQLEXPRESS01" -d "etfsa-piped" -E -i "C:\Projects\etfsa-neo\seed_instruments_temp.sql"
sqlcmd -S "localhost\SQLEXPRESS01" -d "etfsa-piped" -E -Q "SELECT COUNT(*) FROM Instruments"
