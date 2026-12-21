USE TransfermarktDB;

SELECT * FROM View_Players_Detail;

EXEC sp_new_select_Top_Market_Values @top_n = 10;

EXEC sp_new_insert_Table_Transfers @player_id = 3, @to_club_id = 1, @type_id = 1, @transfer_fee = 25000000;

SELECT * FROM View_Transfers_Detail;

UPDATE Table_Players SET market_value = 40000000 WHERE player_id = 4;

EXEC sp_new_select_Player_Value_History @player_id = 4;

EXEC sp_new_select_Club_Statistics;

EXEC sp_new_select_League_Value_Rank @top_n = 3;