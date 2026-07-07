using Godot;
using System;

public partial class ShopListItem : PanelContainer
{
	[Export]
	private TextureRect IconTextureRect;
	[Export]
	private Label NameLabel, PriceLabel, DescriptionLabel, QuantityLabel;
	[Export]
	private Button Submit, PlusButton, MinusButton;
	[Export]
	private LineEdit QuantityLineEdit;
	[Signal]
	public delegate void SubmitClickedEventHandler(int Index, int Quantity);
	public int Index;
	private ShopItem Item;
	private int SelectedQuantity = 1;
	public bool IsBuy = true;

	public void SetUp(ShopItem item)
	{
		SetUpUI(item);
		LinkClickListener();
	}

	private void SetUpUI(ShopItem item)
	{
		Item = item;
		IconTextureRect.Texture = item.CurrentItem.Icon;
		NameLabel.Text = item.CurrentItem.Name;
		DescriptionLabel.Text = item.CurrentItem.Description;
		var Price = !IsBuy == true ? item.CurrentItem.PurchasePrice : item.CurrentItem.SellPrice;
		PriceLabel.Text = $"Price: {Price} S.D";
		QuantityLabel.Text = $"Stock: {item.Amount}";
		Submit.Text = IsBuy == true ? "Buy" : "Sell";
		SetSelectedQuantity(1);
	}

	private void LinkClickListener()
	{
		PlusButton.Pressed += OnPlusPressed;
		MinusButton.Pressed += OnMinusPressed;
		Submit.Pressed += OnSubmitPressed;
		QuantityLineEdit.TextSubmitted += OnQuantitySubmitted;
		QuantityLineEdit.FocusExited += OnQuantityFocusExited;
	}

	private void OnSubmitPressed()
	{
		EmitSignal(SignalName.SubmitClicked, Index, GetSelectedQuantity());
	}

	private void OnPlusPressed()
	{
		SetSelectedQuantity(SelectedQuantity + 1);
	}

	private void OnMinusPressed()
	{
		SetSelectedQuantity(SelectedQuantity - 1);
	}

	private void OnQuantitySubmitted(string text)
	{
		ValidateLineEdit(text);
	}

	private void OnQuantityFocusExited()
	{
		ValidateLineEdit(QuantityLineEdit.Text);
	}

	private void ValidateLineEdit(string text)
	{
		if (!int.TryParse(text, out int quantity))
		{
			quantity = 1;
		}

		SetSelectedQuantity(quantity);
	}

	private void SetSelectedQuantity(int quantity)
	{
		if (Item == null)
			return;

		quantity = Math.Clamp(quantity, 1, Item.Amount);
		SelectedQuantity = quantity;
		QuantityLineEdit.Text = quantity.ToString();
		MinusButton.Disabled = quantity <= 1;
		PlusButton.Disabled = quantity >= Item.Amount;
	}

	public int GetSelectedQuantity()
	{
		return SelectedQuantity;
	}

	public void UpdateQuantity()
	{
		Item.Amount -= SelectedQuantity;
		if (Item.Amount <= 0)
		{
			PlayRemoveAnimation();
		}
		QuantityLabel.Text = $"Stock: {Item.Amount}";
	}

	private void PlayRemoveAnimation()
	{
		PivotOffset = Size / 2;
		MouseFilter = MouseFilterEnum.Ignore;
		Submit.Disabled = true;
		var tween = CreateTween();
		tween.SetEase(Tween.EaseType.In);
		tween.SetTrans(Tween.TransitionType.Cubic);
		tween.Parallel().TweenProperty(this, "scale", Vector2.Zero, 0.25f);
		tween.Parallel().TweenProperty(this, "modulate:a", 0.0f, 0.25f);
		tween.Finished += QueueFree;
	}

	public async void PlayAppearAnimation(float delay)
	{
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

		PivotOffset = Size / 2;
		Scale = Vector2.Zero;
		Modulate = new Color(1, 1, 1, 0);
		Vector2 target = Position;
		Position += new Vector2(0, 20);
		var tween = CreateTween();
		tween.SetEase(Tween.EaseType.Out);
		tween.SetTrans(Tween.TransitionType.Back);
		tween.TweenProperty(this, "scale", Vector2.One, 0.25f)
			.SetDelay(delay);
		tween.Parallel()
			.TweenProperty(this, "modulate:a", 1.0f, 0.25f)
			.SetDelay(delay);
		tween.Parallel()
			.TweenProperty(this, "position", target, 0.25f)
			.SetDelay(delay);
	}

	public override void _ExitTree()
	{
		Submit.Pressed -= OnSubmitPressed;
		PlusButton.Pressed -= OnPlusPressed;
		MinusButton.Pressed -= OnMinusPressed;
		QuantityLineEdit.TextSubmitted -= OnQuantitySubmitted;
		QuantityLineEdit.FocusExited -= OnQuantityFocusExited;
	}
}