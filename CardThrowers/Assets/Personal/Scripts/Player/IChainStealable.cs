/// <summary>
/// 鎖（PlayerChain）によって不揃いカードを奪取され得る対象を表すインターフェース。
/// </summary>
public interface IChainStealable
{
    /// <summary>
    /// 鎖がヒットした際の奪取処理を実行する。
    /// ガード中または奪取対象カードがない場合は false を返す。
    /// </summary>
    /// <param name="thief">鎖を射出した側の PlayerChain</param>
    /// <returns>カード奪取に成功した場合は true、それ以外は false</returns>
    bool TryStealUnpairedCard(PlayerChain thief);
}