package main

import (
	"bytes"
	"encoding/json"
	"errors"
	"fmt"
	"io"
	"net/http"
	"net/url"
	"os"
	"path/filepath"
	"time"
)

// i18nexusAPI is the API of i18nexus.com, where people translate xenon's words.
const i18nexusAPI = "https://api.i18nexus.com/project_resources"

const keyHelp = `i18nexus needs the project's API key, from the xenon project in i18nexus. Set it in your shell:

	export I18NEXUS_API_KEY=<the key>

Never write it into a file in the repo.`

const tokenHelp = `Pushing also needs a personal access token with the "import strings" permission, which you make in your i18nexus account settings. Set it in your shell:

	export I18NEXUS_PERSONAL_ACCESS_TOKEN=<the token>

Never write it into a file in the repo.`

func i18n(root, action string) error {
	key := os.Getenv("I18NEXUS_API_KEY")
	if key == "" {
		return errors.New(keyHelp)
	}
	switch action {
	case "push":
		token := os.Getenv("I18NEXUS_PERSONAL_ACCESS_TOKEN")
		if token == "" {
			return errors.New(tokenHelp)
		}
		return push(root, key, token)
	case "pull":
		return pull(root, key)
	}
	return errors.New("usage: go run ./cmd/design i18n push|pull")
}

// push uploads en.json as i18nexus's English, which leaves words removed from en.json in place.
func push(root, key, token string) error {
	english, err := os.ReadFile(filepath.Join(root, "shared/words/en.json"))
	if err != nil {
		return err
	}
	if !json.Valid(english) {
		return errors.New("shared/words/en.json isn't valid JSON")
	}
	body, err := json.Marshal(map[string]any{
		"languages": map[string]json.RawMessage{"project_base_language": english},
		"overwrite": true,
	})
	if err != nil {
		return err
	}
	if _, err := call(http.MethodPost, "/import.json", key, token, body); err != nil {
		return err
	}
	fmt.Println("Pushed shared/words/en.json. i18nexus imports it in the background.")
	return nil
}

// pull downloads every language but English into shared/words.
func pull(root, key string) error {
	data, err := call(http.MethodGet, "/languages.json", key, "", nil)
	if err != nil {
		return err
	}
	var languages struct {
		Collection []struct {
			Code string `json:"full_code"`
			Base bool   `json:"base_language"`
		} `json:"collection"`
	}
	if err := json.Unmarshal(data, &languages); err != nil {
		return fmt.Errorf("reading i18nexus's languages: %w", err)
	}
	for _, language := range languages.Collection {
		if language.Base || language.Code == "en" {
			continue
		}
		words, err := call(http.MethodGet, "/translations/"+url.PathEscape(language.Code)+".json", key, "", nil)
		if err != nil {
			return err
		}
		file := filepath.Join(root, "shared/words", language.Code+".json")
		if err := writeIndented(file, words); err != nil {
			return fmt.Errorf("%s: %w", language.Code, err)
		}
		fmt.Println("Pulled", filepath.Join("shared/words", language.Code+".json"))
	}
	fmt.Println("Run go run ./cmd/design to make the apps' files from them.")
	return nil
}

// writeIndented writes JSON with sorted keys, so a pull changes only the words that changed.
func writeIndented(file string, data []byte) error {
	var words map[string]any
	if err := json.Unmarshal(data, &words); err != nil {
		return err
	}
	var b bytes.Buffer
	encoder := json.NewEncoder(&b)
	encoder.SetEscapeHTML(false)
	encoder.SetIndent("", "  ")
	if err := encoder.Encode(words); err != nil {
		return err
	}
	return os.WriteFile(file, b.Bytes(), 0o644)
}

var i18nexusClient = &http.Client{Timeout: time.Minute}

// call calls i18nexus's API, keeping the key and token out of every error.
func call(method, path, key, token string, body []byte) ([]byte, error) {
	request, err := http.NewRequest(method, i18nexusAPI+path+"?api_key="+url.QueryEscape(key), bytes.NewReader(body))
	if err != nil {
		return nil, errors.New("making the request to i18nexus failed")
	}
	request.Header.Set("Content-Type", "application/json")
	if token != "" {
		request.Header.Set("Authorization", "Bearer "+token)
	}
	response, err := i18nexusClient.Do(request)
	if err != nil {
		// The error's URL holds the key.
		var urlErr *url.Error
		if errors.As(err, &urlErr) {
			err = urlErr.Err
		}
		return nil, fmt.Errorf("reaching i18nexus: %w", err)
	}
	defer response.Body.Close()
	data, err := io.ReadAll(response.Body)
	if err != nil {
		return nil, fmt.Errorf("reading i18nexus's answer: %w", err)
	}
	if response.StatusCode != http.StatusOK {
		return nil, fmt.Errorf("i18nexus answered %s to %s %s: %s", response.Status, method, path, bytes.TrimSpace(data))
	}
	return data, nil
}
