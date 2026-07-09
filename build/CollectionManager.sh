#!/usr/bin/env bash

set -e

# Resolve the directory where this script lives
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# Solution directory is the parent of build/
SOLUTION_DIR="$(dirname "$SCRIPT_DIR")"

# Find .sln or .slnx
SOLUTION_FILE=$(find "$SOLUTION_DIR" -maxdepth 1 -type f \( -name "*.sln" -o -name "*.slnx" \) | head -n 1)

if [ -z "$SOLUTION_FILE" ]; then
    echo "ERROR: No solution file found next to build folder."
    exit 1
fi

echo "Using solution file: $SOLUTION_FILE"

# Main project file
MAIN_PROJECT="$SOLUTION_DIR/TSCSP.Core/TSCSP.Core.csproj"
echo "Main project file: $MAIN_PROJECT"

# Directory containing the main project
MAIN_PROJECT_DIR="$(dirname "$MAIN_PROJECT")"

# Function to compute relative paths
get_relative_path() {
    local from="$1"
    local to="$2"

    # Use Python for reliable cross-platform relative path resolution
    python3 - <<EOF
import os
print(os.path.relpath("$to", "$from"))
EOF
}

# Find all projects under ContextCollector/
PROJECTS=$(find "$SOLUTION_DIR/ContextCollector" -type f -name "*.csproj")

# Loop through each discovered project
for proj in $PROJECTS; do
    # Skip self-reference
    if [ "$proj" = "$MAIN_PROJECT" ]; then
        continue
    fi

    REL_PATH=$(get_relative_path "$MAIN_PROJECT_DIR" "$proj")

    echo "Relative project path: $REL_PATH"

    # Check if already referenced
    if grep -q "$REL_PATH" "$MAIN_PROJECT"; then
        echo "Already referenced: $REL_PATH"
        continue
    fi

    echo "Adding ProjectReference: $REL_PATH"

    # Insert the ProjectReference into the .csproj file
    # If no ItemGroup exists, create one
    if ! grep -q "<ItemGroup>" "$MAIN_PROJECT"; then
        echo "  <ItemGroup>" >> "$MAIN_PROJECT"
        echo "  </ItemGroup>" >> "$MAIN_PROJECT"
    fi

    # Append the reference inside the last ItemGroup
    sed -i "/<ItemGroup>/a \ \ \ \ <ProjectReference Include=\"$REL_PATH\" />" "$MAIN_PROJECT"
done

echo "Updated project file saved."
