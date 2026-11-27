package bind

import (
	"encoding/json"

	"github.com/heyxenon/xenon/libxenon/accounts"
	"github.com/heyxenon/xenon/libxenon/internal/words"
	"github.com/heyxenon/xenon/libxenon/thinking"
)

// accountList answers with every account, signed in or not.
func (x *Xenon) accountList() (string, error) {
	listed := []accounts.Status{}
	for _, a := range x.accounts {
		listed = append(listed, a.Status())
	}
	return reply(listed, nil)
}

// accountCall runs an account call on the provider args name, e.g.
// {"provider":"chatgpt"}, and account.cancel without one cancels every
// sign-in.
func (x *Xenon) accountCall(name, args string) (string, error) {
	var in struct{ Provider string }
	if err := json.Unmarshal([]byte(args), &in); err != nil {
		return "", err
	}
	if name == "account.cancel" && in.Provider == "" {
		for _, a := range x.accounts {
			a.Cancel()
		}
		return "{}", nil
	}
	a, err := x.account(in.Provider)
	if err != nil {
		return "", err
	}
	switch name {
	case "account.signIn": // can take minutes
		return reply(a.SignIn(x.ctx))
	case "account.cancel":
		a.Cancel()
		return "{}", nil
	}
	return "{}", a.SignOut()
}

// account is the account with provider.
func (x *Xenon) account(provider string) (*accounts.Account, error) {
	for _, a := range x.accounts {
		if a.Provider.ID == provider {
			return a, nil
		}
	}
	return nil, &words.Word{Key: "account.unknown", Args: words.Args{"provider": provider}}
}

// thinkingAccounts gives thinking each account, by provider, to call its
// models with.
func (x *Xenon) thinkingAccounts() map[string]thinking.Account {
	byProvider := map[string]thinking.Account{}
	for _, a := range x.accounts {
		byProvider[a.Provider.ID] = thinking.Account{API: a.Provider.API, Tokens: a}
	}
	return byProvider
}

// models answers with catwalk's providers and those of the accounts signed in
// here.
func (x *Xenon) models() (string, error) {
	providers := thinking.Models()
	for _, a := range x.accounts {
		if a.Status().Email == "" {
			continue
		}
		offered, err := a.Models(x.ctx)
		if err != nil {
			return "", err
		}
		providers = append(providers, thinking.AccountProvider(a.Provider, offered))
	}
	return reply(providers, nil)
}
