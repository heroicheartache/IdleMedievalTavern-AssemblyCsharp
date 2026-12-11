internal interface IContext
{
	void LoadFromDisk();

	void ClearAll();

	void ClearTavern(int tavernNumber);

	string Backup();

	void Restore(string stringBackup);
}
